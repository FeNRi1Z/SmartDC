using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace backend.Services.Sensor
{
    public class SensorEventService : ISensorEventService
    {
        private readonly DataContext _context;
        private readonly IHubContext<SensorEventHub> _hub;
        private readonly EmailService _emailService;

        public SensorEventService(DataContext context, IHubContext<SensorEventHub> hub, EmailService emailService)
        {
            _context = context;
            _hub = hub;
            _emailService = emailService;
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

            // ===== NEW: snapshot timestamp BEFORE create events
            var lastTimestampBefore = await _context.SensorEvents
                .Where(e => e.event_type_!.type_name != "Anomaly")
                .MaxAsync(e => (DateTime?)e.timestamp) ?? DateTime.MinValue;
            // ================================================

            var sensorQuery = _context.Sensors
                .Include(s => s.sensor_type_)
                .Where(s =>
                    s.sensor_type_!.type_name != "Cam." &&
                    s.sensor_type_!.type_name != "Power");

            if (sensorId.HasValue)
                sensorQuery = sensorQuery.Where(s => s.id == sensorId.Value);

            var sensors = await sensorQuery.ToListAsync();

            int eventsCreated = 0;

            foreach (var sensor in sensors)
            {
                Console.WriteLine($"Processing sensor: {sensor.sensor_name} ({sensor.id})");

                // Clear old events (optional)
                if (clearExisting)
                {
                    var oldEvents = _context.SensorEvents
                        .Include(e => e.event_type_)
                        .Where(e => e.sensor_!.id == sensor.id &&
                                    e.event_type_!.type_name != "Anomaly");

                    _context.SensorEvents.RemoveRange(oldEvents);
                    await _context.SaveChangesAsync();
                }

                if (sensor.config == null ||
                    !sensor.config.ContainsKey("upper_threshold") ||
                    !sensor.config.ContainsKey("lower_threshold"))
                {
                    Console.WriteLine($"⚠ Sensor '{sensor.sensor_name}' skipped: thresholds missing.");
                    continue;
                }

                float upper = float.Parse(((JsonElement)sensor.config["upper_threshold"]).ToString());
                float lower = float.Parse(((JsonElement)sensor.config["lower_threshold"]).ToString());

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

                string lastState = "Normal";

                foreach (var point in history)
                {
                    string currentState =
                        point.value > upper ? "Critical High" :
                        point.value < lower ? "Critical Low" :
                        "Normal";

                    if (currentState != lastState)
                    {
                        var newEvent = new SensorEvents
                        {
                            sensor_ = sensor,
                            event_type_ = eventTypeMap[currentState],
                            timestamp = point.timestamp,
                            suggestion = string.Empty,
                            notification_sent = false
                        };

                        _context.SensorEvents.Add(newEvent);
                        eventsCreated++;
                        lastState = currentState;
                    }
                }

                sensor.last_event_type = lastState;

                await _context.SaveChangesAsync();
            }

            return eventsCreated;
        }

        public async Task<BackfillAnomalyResponse> BackfillAnomalyEventsAsync(Guid? sensorId = null, DateTime? start = null, DateTime? end = null, bool clearExisting = false)
        {
            var sensors = await _context.Sensors
                        .AsNoTracking()
                        .Include(s => s.sensor_type_)
                        .Include(s => s!.equipment_)
                            .ThenInclude(eq => eq!.room_)
                        .Include(s => s!.equipment_)
                            .ThenInclude(eq => eq!.equipment_type_)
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

                // 1) Clear existing anomaly events + window (optional)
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

                // 2) Load raw sensor data for this sensor
                var raw = await _context.SensorData
                    .AsNoTracking()
                    .Where(d => d.sensor_id == sensor.id)
                    .Where(d => !start.HasValue || d.timestamp >= start.Value)
                    .Where(d => !end.HasValue || d.timestamp <= end.Value)
                    .OrderBy(d => d.timestamp)
                    .ToListAsync();

                if (raw.Count < 10)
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

                // ===============================
                // 3) Bucket series for DETECTION
                // ===============================

                var bucket = raw
                    .GroupBy(d => new DateTime(
                        d.timestamp.Year,
                        d.timestamp.Month,
                        d.timestamp.Day,
                        d.timestamp.Hour,
                        d.timestamp.Minute,
                        0))
                    .Select(g => new
                    {
                        Ts = g.Key,
                        Avg = (float)g.Average(x => x.value)
                    })
                    .OrderBy(x => x.Ts)
                    .ToList();

                if (bucket.Count < 20)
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

                // ===============================
                // 4) Training baseline (20% head)
                // ===============================

                var p = CusumCalculator.ComputeBaseline(
                    bucket.Select(x => x.Avg).ToList(),
                    sensor.sensor_type_?.type_name
                );

                // ===============================
                // 5) RUN CUSUM on bucket series
                // ===============================

                float UC = 0;
                float LC = 0;
                bool inUpState = false;
                bool inDownState = false;

                DateTime? lastEventTime = null;
                TimeSpan cooldown = TimeSpan.FromMinutes(15);

                var pendingEvents = new List<SensorEvents>();
                var pendingWindows = new List<SensorAnomalyWindows>();

                var rawArray = raw.ToArray();
                int rawStartIdx = 0;


                foreach (var b in bucket)
                {
                    float diff = b.Avg - p.Mean;

                    UC = Math.Max(0, UC + diff - p.K);
                    LC = Math.Min(0, LC + diff + p.K);

                    bool up = UC > p.Ucl;
                    bool down = LC < p.Lcl;

                    // reset run-state when back to normal
                    if (!up && !down)
                    {
                        inUpState = false;
                        inDownState = false;
                        continue;
                    }

                    // block duplicate events in same run
                    if (up && inUpState) continue;
                    if (down && inDownState) continue;

                    inUpState = up;
                    inDownState = down;

                    // ===============================
                    // COOLDOWN CHECK
                    // ===============================
                    if (lastEventTime.HasValue &&
                        (b.Ts - lastEventTime.Value) < cooldown)
                    {
                        continue;
                    }

                    // update last event time
                    lastEventTime = b.Ts;

                    // ===============================
                    // 6) CREATE EVENT
                    // ===============================

                    var ev = new SensorEvents
                    {
                        sensor_id = sensor.id,
                        event_type_id = anomalyType.id,
                        timestamp = b.Ts,
                        suggestion = "PENDING...",
                        notification_sent = false
                    };

                    pendingEvents.Add(ev);

                    // ===============================
                    // 7) RAW WINDOW for FORENSICS
                    // ===============================

                    var windowStart = b.Ts.AddMinutes(-60);

                    while (rawStartIdx < rawArray.Length && rawArray[rawStartIdx].timestamp < windowStart)
                    {
                        rawStartIdx++;
                    }

                    var windowRaw = new List<SensorData>();
                    for (int i = rawStartIdx; i < rawArray.Length; i++)
                    {
                        if (rawArray[i].timestamp > b.Ts) break;
                        windowRaw.Add(rawArray[i]);
                    }

                    var windowSeries = windowRaw
                        .Select(x => (x.timestamp, x.value))
                        .ToList();

                    var seq = CusumCalculator.ComputeCusumWindow(windowSeries, p);

                    var cusumMap = seq.points
                        .GroupBy(x => x.ts)
                        .ToDictionary(g => g.Key, g => g.Last());

                    // ===============================
                    // 8) SAVE WINDOW POINTS
                    // ===============================

                    foreach (var r in windowRaw)
                    {
                        float uc = 0;
                        float lc = 0;

                        if (cusumMap.TryGetValue(r.timestamp, out var cp))
                        {
                            uc = cp.uc;
                            lc = cp.lc;
                        }

                        pendingWindows.Add(new SensorAnomalyWindows
                        {
                            anomaly_event_ = ev,
                            timestamp = r.timestamp,
                            value = r.value,
                            bucket_value = b.Avg,
                            uc_value = uc,
                            lc_value = lc,
                            baseline_mean = p.Mean,
                            baseline_sigma = p.Sigma,
                            k = p.K,
                            ucl = p.Ucl,
                            lcl = p.Lcl
                        });
                    }

                    sensorAnomalies++;
                    totalEvents++;
                }

                if (pendingEvents.Any())
                    await _context.SensorEvents.AddRangeAsync(pendingEvents);

                if (pendingWindows.Any())
                    await _context.SensorAnomalyWindows.AddRangeAsync(pendingWindows);

                await _context.SaveChangesAsync();

                // สรุปผลต่อ sensor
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
        // ใช้ช่วงต้นของข้อมูล 20% (training window) เป็น baseline สมมติว่าเป็นสภาวะปกติ
        public static CusumParams ComputeBaseline(List<float> values, string? sensorTypeName)
        {
            if (values == null || values.Count < 10)
                throw new Exception("Not enough data for CUSUM baseline (min 10 points required).");

            // 1) เลือก training segment: ใช้ ~20% แรกของข้อมูล แต่ไม่น้อยกว่า 10 จุด
            int trainingCount = Math.Max(10, (int)Math.Round(values.Count * 0.2));
            trainingCount = Math.Min(trainingCount, values.Count);
            var training = values.Take(trainingCount).ToList();

            // float mean = 21f;
            float mean = training.Average();
            float sigma = (float)Math.Sqrt(training
                .Select(v => Math.Pow(v - mean, 2))
                .Average());

            if (sigma <= 0f || float.IsNaN(sigma))
                throw new Exception("Sigma is zero or NaN, cannot compute CUSUM baseline.");

            string type = sensorTypeName?.ToLowerInvariant() ?? string.Empty;

            // 2) ตั้งค่า k และ decision interval (h) ตามหลัก CUSUM
            float kFactor;
            float hFactor;

            if (type.Contains("power"))
            {
                kFactor = 1f;
                hFactor = 6.0f;
            }
            else if (type.Contains("humid"))
            {
                kFactor = 0.85f;
                hFactor = 5.5f;
            }
            else
            {
                kFactor = 0.5f;
                hFactor = 4.0f;
            }

            // ป้องกัน sigma เล็กเกินไป
            if (sigma < 0.001f)
                sigma = 0.001f;

            float k = kFactor * sigma;
            float ucl = hFactor * sigma;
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
                float deviation = point.x - p.Mean;

                UC = Math.Max(0, UC + deviation - p.K);
                LC = Math.Min(0, LC + deviation + p.K);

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
