using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using backend.Data;
using backend.Models;
using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;

namespace backend.Services.Sensor
{
    public class SensorEventService : ISensorEventService
    {
        private readonly DataContext _context;
        private readonly OpenRouterService _llm;

        public SensorEventService(DataContext context, OpenRouterService llm)
        {
            _context = context;
            _llm = llm;
        }

        public async Task<int> BackfillThresholdEventsAsync(Guid? sensorId = null, DateTime? start = null, DateTime? end = null, bool clearExisting = false)
        {
            // 1) Load EventTypes
            var eventTypes = await _context.EventTypes.ToListAsync();
            var eventTypeMap = eventTypes.ToDictionary(e => e.type_name, e => e);

            string[] requiredTypes = { "Normal", "Critical High", "Critical Low" };
            foreach (var t in requiredTypes)
            {
                if (!eventTypeMap.ContainsKey(t))
                    throw new Exception($"EventTypes table missing type_name = '{t}'");
            }

            // 2) Load sensors, exclude Cam. and Power
            var sensorQuery = _context.Sensors
                .Include(s => s.sensor_type_)
                .Where(s =>
                    s.sensor_type_!.type_name != "Cam." &&
                    s.sensor_type_!.type_name != "Power");

            if (sensorId.HasValue)
                sensorQuery = sensorQuery.Where(s => s.id == sensorId.Value);

            var sensors = await sensorQuery.ToListAsync();

            int eventsCreated = 0;

            // 3) Process each sensor
            foreach (var sensor in sensors)
            {
                Console.WriteLine($"Processing sensor: {sensor.sensor_name} ({sensor.id})");

                // 3.1 Clear previous threshold events (Optional)
                if (clearExisting)
                {
                    var oldEvents = _context.SensorEvents
                        .Include(e => e.event_type_)
                        .Where(e => e.sensor_!.id == sensor.id &&
                                    e.event_type_!.type_name != "Anomaly");

                    _context.SensorEvents.RemoveRange(oldEvents);
                    await _context.SaveChangesAsync();
                }

                // 3.2 Extract threshold from JSON config
                if (sensor.config == null ||
                    !sensor.config.ContainsKey("upper_threshold") ||
                    !sensor.config.ContainsKey("lower_threshold"))
                {
                    Console.WriteLine($"⚠ Sensor '{sensor.sensor_name}' skipped: thresholds missing in config.");
                    continue;
                }

                float upper = float.Parse(((JsonElement)sensor.config["upper_threshold"]).ToString());
                float lower = float.Parse(((JsonElement)sensor.config["lower_threshold"]).ToString());

                // 3.3 Load SensorData timeline
                var dataQuery = _context.SensorData
                    .Where(d => d.sensor_!.id == sensor.id);

                if (start.HasValue)
                    dataQuery = dataQuery.Where(d => d.timestamp >= start.Value);

                if (end.HasValue)
                    dataQuery = dataQuery.Where(d => d.timestamp <= end.Value);

                var history = await dataQuery
                    .OrderBy(d => d.timestamp)
                    .ToListAsync();

                if (!history.Any())
                    continue;

                // 3.4 State machine start
                string lastState = "Normal";

                foreach (var point in history)
                {
                    string currentState;

                    if (point.value > upper)
                        currentState = "Critical High";
                    else if (point.value < lower)
                        currentState = "Critical Low";
                    else
                        currentState = "Normal";

                    // 3.5 Detect transition
                    if (currentState != lastState)
                    {
                        var newEvent = new SensorEvents
                        {
                            sensor_ = sensor,
                            event_type_ = eventTypeMap[currentState],
                            timestamp = point.timestamp,
                            suggestion = string.Empty
                        };

                        _context.SensorEvents.Add(newEvent);
                        eventsCreated++;
                        lastState = currentState;
                    }
                }

                // 3.6 Update last_event_type
                sensor.last_event_type = lastState;

                await _context.SaveChangesAsync();
            }

            return eventsCreated;
        }

        public async Task<BackfillAnomalyResponse> BackfillAnomalyEventsAsync(Guid? sensorId = null, DateTime? start = null, DateTime? end = null, bool clearExisting = false)
        {
            var sensors = await _context.Sensors
                .Include(s => s.sensor_type_)
                .Where(s => s.sensor_type_!.type_name != "Cam.")
                .Where(s => !sensorId.HasValue || s.id == sensorId.Value)
                .ToListAsync();

            var anomalyType = await _context.EventTypes
                .FirstOrDefaultAsync(e => e.type_name == "Anomaly");

            if (anomalyType == null)
                throw new Exception("EventTypes table missing 'Anomaly'");


            int totalEvents = 0;
            var summary = new List<BackfillAnomalySummaryItem>();

            foreach (var sensor in sensors)
            {
                int sensorAnomalies = 0;

                // 1) Clear existing
                if (clearExisting)
                {
                    var oldEvents = await _context.SensorEvents
                        .Where(e => e.sensor_id == sensor.id &&
                                    e.event_type_id == anomalyType.id)
                        .ToListAsync();

                    var oldEventIds = oldEvents.Select(e => e.id).ToList();

                    var oldWindows = await _context.SensorAnomalyWindows
                        .Where(w => oldEventIds.Contains(w.anomaly_event_id))
                        .ToListAsync();

                    _context.SensorAnomalyWindows.RemoveRange(oldWindows);
                    _context.SensorEvents.RemoveRange(oldEvents);
                    await _context.SaveChangesAsync();
                }

                // 2) Load data
                var raw = await _context.SensorData
                    .Where(d => d.sensor_id == sensor.id)
                    .Where(d => !start.HasValue || d.timestamp >= start.Value)
                    .Where(d => !end.HasValue || d.timestamp <= end.Value)
                    .OrderBy(d => d.timestamp)
                    .ToListAsync();

                if (raw.Count < 20)
                {
                    summary.Add(new BackfillAnomalySummaryItem
                    {
                        sensor_id = sensor.id,
                        sensor_name = sensor.sensor_name,
                        sensor_type = sensor.sensor_type_?.type_name ?? "Unknown",
                        anomalies = 0
                    });
                    continue;
                }

                // 3) Bucket by minute
                var bucket = raw
                    .GroupBy(d => new DateTime(d.timestamp.Year, d.timestamp.Month, d.timestamp.Day,
                                               d.timestamp.Hour, d.timestamp.Minute, 0))
                    .Select(g => new { Ts = g.Key, Avg = (float)g.Average(x => x.value) })
                    .OrderBy(x => x.Ts)
                    .ToList();

                var p = CusumCalculator.ComputeBaseline(
                    bucket.Select(x => x.Avg).ToList(),
                    sensor.sensor_type_?.type_name
                );

                float UC = 0;
                float LC = 0;

                bool inUpAnomaly = false;
                bool inDownAnomaly = false;

                foreach (var b in bucket)
                {
                    UC = Math.Max(0, UC + (b.Avg - p.Mean - p.K));
                    LC = Math.Min(0, LC + (b.Avg - p.Mean + p.K));

                    bool upTriggered = UC > p.Ucl;
                    bool downTriggered = LC < p.Lcl;

                    // ✅ reset state เมื่อกลับเข้าปกติ
                    if (!upTriggered && !downTriggered)
                    {
                        inUpAnomaly = false;
                        inDownAnomaly = false;
                        continue;
                    }

                    // ✅ block duplicate events
                    if (upTriggered && inUpAnomaly) continue;
                    if (downTriggered && inDownAnomaly) continue;

                    // ✅ mark state
                    inUpAnomaly = upTriggered;
                    inDownAnomaly = downTriggered;

                    // ✅ create event only once per anomaly transition
                    var ev = new SensorEvents
                    {
                        sensor_id = sensor.id,
                        event_type_id = anomalyType.id,
                        timestamp = b.Ts,
                        suggestion = ""
                    };

                    _context.SensorEvents.Add(ev);
                    await _context.SaveChangesAsync();

                    // var ws = b.Ts.AddMinutes(-60);

                    // var windowRaw = raw
                    //     .Where(x => x.timestamp >= ws && x.timestamp <= b.Ts)
                    //     .ToList();

                    // foreach (var r in windowRaw)
                    // {
                    //     _context.SensorAnomalyWindows.Add(new SensorAnomalyWindows
                    //     {
                    //         anomaly_event_id = ev.id,
                    //         timestamp = r.timestamp,
                    //         value = r.value,
                    //         bucket_value = b.Avg,
                    //         uc_value = UC,
                    //         lc_value = LC,
                    //         baseline_mean = p.Mean,
                    //         baseline_sigma = p.Sigma,
                    //         k = p.K,
                    //         ucl = p.Ucl,
                    //         lcl = p.Lcl
                    //     });
                    // }

                    // await _context.SaveChangesAsync();
                    var ws = b.Ts.AddMinutes(-60);

                    var windowRaw = raw
                        .Where(x => x.timestamp >= ws && x.timestamp <= b.Ts)
                        .ToList(); // โหลดข้อมูลดิบมา

                    // [FIX] 1. แปลงข้อมูลให้เข้าฟอร์แมตที่ ComputeCusumWindow ต้องการ
                    var windowForCalc = windowRaw.Select(x => (x.timestamp, x.value)).ToList();

                    // [FIX] 2. คำนวณ CUSUM sequence ใหม่สำหรับ Window นี้โดยเฉพาะ
                    // โดยใช้ Parameter (Mean, Sigma, K) เดียวกับที่คำนวณตอน Trigger
                    var cusumSequence = CusumCalculator.ComputeCusumWindow(windowForCalc, p);

                    // [FIX] 3. สร้าง Dictionary เพื่อ Map ค่าตาม Timestamp (หรือวนลูปตาม Sequence เลยก็ได้)
                    var cusumMap = cusumSequence.points.ToDictionary(x => x.ts, x => x);

                    foreach (var r in windowRaw)
                    {
                        // ดึงค่า UC/LC ที่ถูกต้อง ณ เวลานั้นๆ
                        float correctUC = 0;
                        float correctLC = 0;

                        if (cusumMap.TryGetValue(r.timestamp, out var calculatedPoint))
                        {
                            correctUC = calculatedPoint.uc;
                            correctLC = calculatedPoint.lc;
                        }

                        _context.SensorAnomalyWindows.Add(new SensorAnomalyWindows
                        {
                            anomaly_event_id = ev.id,
                            timestamp = r.timestamp,
                            value = r.value,
                            bucket_value = b.Avg,
                            uc_value = correctUC, // <--- ใช้ค่าที่คำนวณใหม่ตามเวลาจริง
                            lc_value = correctLC, // <--- ใช้ค่าที่คำนวณใหม่ตามเวลาจริง
                            baseline_mean = p.Mean,
                            baseline_sigma = p.Sigma,
                            k = p.K,
                            ucl = p.Ucl,
                            lcl = p.Lcl
                        });
                    }

                    await _context.SaveChangesAsync();

                    // Suggestion
                    var evWithSensor = await _context.SensorEvents
                        .Include(e => e.sensor_)
                            .ThenInclude(s => s!.sensor_type_)
                        .FirstAsync(e => e.id == ev.id);

                    await GenerateSuggestionAsync(evWithSensor);

                    sensorAnomalies++;
                    totalEvents++;
                }

                // ✅ Add summary per sensor
                summary.Add(new BackfillAnomalySummaryItem
                {
                    sensor_id = sensor.id,
                    sensor_name = sensor.sensor_name,
                    sensor_type = sensor.sensor_type_?.type_name ?? "Unknown",
                    anomalies = sensorAnomalies
                });
            }

            return new BackfillAnomalyResponse
            {
                message = "Anomaly backfill completed",
                sensors_processed = sensors.Count,
                total_anomalies = totalEvents,
                summary = summary
            };
        }

        private async Task GenerateSuggestionAsync(SensorEvents ev)
        {
            var windows = await _context.SensorAnomalyWindows
                .Where(w => w.anomaly_event_id == ev.id)
                .OrderBy(w => w.timestamp)
                .ToListAsync();

            if (!windows.Any()) return;

            var ctx = new AnomalyPromptContext
            {
                sensor_name = ev.sensor_?.sensor_name ?? "Unknown",
                sensor_type = ev.sensor_?.sensor_type_?.type_name ?? "Unknown",
                baseline_mean = windows[0].baseline_mean,
                baseline_sigma = windows[0].baseline_sigma,
                ucl = windows[0].ucl,
                lcl = windows[0].lcl,
                cusum_uc_peak = windows.Max(x => x.uc_value),
                cusum_lc_peak = windows.Min(x => x.lc_value),
                first_values = windows.Take(5).Select(x => x.value).ToList(),
                last_values = windows.TakeLast(5).Select(x => x.value).ToList()
            };

            string prompt = windows.Count < 10
                ? AnomalyPromptBuilder.BuildInsufficientData(ctx)
                : AnomalyPromptBuilder.Build(ctx);

            var text = await _llm.AskAsync(prompt);

            ev.suggestion = text;
            await _context.SaveChangesAsync();
        }
    }

    public class CusumParams
    {
        public float Mean { get; set; }
        public float Sigma { get; set; }
        public float K { get; set; }
        public float Ucl { get; set; }
        public float Lcl { get; set; }
    }

    public class CusumResult
    {
        public float mean { get; set; }
        public float sigma { get; set; }
        public float k { get; set; }
        public float ucl { get; set; }
        public float lcl { get; set; }
        public List<(DateTime ts, float x, float uc, float lc)> points { get; set; } = new();
    }

    public static class CusumCalculator
    {
        // คำนวณ baseline + auto-tune k / UCL ตาม sensor type
        public static CusumParams ComputeBaseline(List<float> values, string? sensorTypeName)
        {
            if (values.Count < 5)
                throw new Exception("Not enough data for baseline.");

            float mean = values.Average();
            float sigma = (float)Math.Sqrt(values
                .Select(v => Math.Pow(v - mean, 2))
                .Average());

            if (sigma <= 0)
                throw new Exception("Sigma is zero, cannot compute CUSUM.");

            string type = sensorTypeName?.ToLowerInvariant() ?? string.Empty;

            float kFactor;
            float limitFactor;

            if (type.Contains("power"))
            {
                kFactor = 1.0f;   // k = 1σ
                limitFactor = 6f; // UCL/LCL = ±6σ
            }
            else
            {
                kFactor = 0.25f;  // k = 0.25σ
                limitFactor = 3f; // UCL/LCL = ±3σ
            }

            // กัน sigma เล็กเกินไป
            if (sigma < 0.001f)
                sigma = 0.001f;

            float k = kFactor * sigma;
            float ucl = limitFactor * sigma;
            float lcl = -ucl;

            return new CusumParams
            {
                Mean = mean,
                Sigma = sigma,
                K = k,
                Ucl = ucl,
                Lcl = lcl
            };
        }

        // ใช้คำนวณ CUSUM sequence สำหรับ window (ใช้ตอนสร้างกราฟ)
        public static CusumResult ComputeCusumWindow(List<(DateTime ts, float x)> window, CusumParams p)
        {
            float UC = 0;
            float LC = 0;

            var list = new List<(DateTime ts, float x, float uc, float lc)>();

            foreach (var point in window)
            {
                UC = Math.Max(0, UC + (point.x - p.Mean - p.K));
                LC = Math.Min(0, LC + (point.x - p.Mean + p.K));

                list.Add((point.ts, point.x, UC, LC));
            }

            return new CusumResult
            {
                mean = p.Mean,
                sigma = p.Sigma,
                k = p.K,
                ucl = p.Ucl,
                lcl = p.Lcl,
                points = list
            };
        }
    }
}