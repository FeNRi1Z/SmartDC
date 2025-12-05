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

        public SensorEventService(DataContext context, IHubContext<SensorEventHub> hub, EmailService emailService)
        {
            _context = context;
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

        public async Task<BackfillAnomalyResponse> BackfillAnomalyEventsAsync(
            Guid? sensorId = null,
            DateTime? start = null,
            DateTime? end = null,
            bool clearExisting = false)
        {
            if (!start.HasValue || !end.HasValue)
                throw new Exception("Start/End time is required.");

            var sensors = await _context.Sensors
                .AsNoTracking()
                .Include(s => s.sensor_type_)
                .Include(s => s!.equipment_)
                    .ThenInclude(eq => eq!.room_)
                .Include(s => s!.equipment_)
                    .ThenInclude(eq => eq!.equipment_type_)
                .Where(s => s.sensor_type_!.type_name != "Cam." && s.sensor_type_!.type_name != "Power")
                .Where(s => !sensorId.HasValue || s.id == sensorId.Value)
                .ToListAsync();

            var anomalyType = await _context.EventTypes
                .FirstOrDefaultAsync(e => e.type_name == "Anomaly");

            if (anomalyType == null)
                throw new Exception("EventTypes table missing 'Anomaly'");

            int totalEvents = 0;
            var summary = new List<BackfillAnomalySummaryItem>();

            // baseline ต้องใช้ 6 ชั่วโมง = 360 นาที
            const int ROLLING_WINDOW_MINUTES = 360;

            foreach (var sensor in sensors)
            {
                int sensorAnomalies = 0;

                // 1) ล้าง anomaly เดิม (ถ้าขอ)
                if (clearExisting)
                {
                    var oldEvents = await _context.SensorEvents
                        .Where(e => e.sensor_id == sensor.id &&
                                    e.event_type_id == anomalyType.id)
                        .ToListAsync();

                    var ids = oldEvents.Select(e => e.id).ToList();

                    var oldWindows = await _context.SensorAnomalyWindows
                        .Where(w => ids.Contains(w.anomaly_event_id))
                        .ToListAsync();

                    _context.SensorAnomalyWindows.RemoveRange(oldWindows);
                    _context.SensorEvents.RemoveRange(oldEvents);
                    await _context.SaveChangesAsync();
                }

                // 2) load raw data เฉพาะช่วงที่ต้องการ backfill
                var raw = await _context.SensorData
                    .AsNoTracking()
                    .Where(d => d.sensor_id == sensor.id)
                    .Where(d => d.timestamp >= start.Value && d.timestamp <= end.Value)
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

                // 3) bucket 1 นาที
                var bucket = raw
                    .GroupBy(d => new DateTime(
                        d.timestamp.Year, d.timestamp.Month, d.timestamp.Day,
                        d.timestamp.Hour, d.timestamp.Minute, 0))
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

                // 3.1) หา cooling cycle periods ทั้งหมดก่อน (เฉพาะ temperature sensor)
                var bucketPairs = bucket.Select(b => (b.Ts, b.Avg)).ToList();
                List<(DateTime Start, DateTime End)> coolingPeriods;

                // ตรวจสอบว่าเป็น sensor ประเภทไหน
                bool isTemperatureSensor = sensor.sensor_type_?.type_name?.ToLower().Contains("temp") ?? false;
                bool isHumiditySensor = sensor.sensor_type_?.type_name?.ToLower().Contains("hum") ?? false;

                if (isTemperatureSensor)
                {
                    coolingPeriods = CoolingCycleDetector.FindAllCoolingPeriods(bucketPairs, "temperature");
                    Console.WriteLine($"[Sensor: {sensor.sensor_name} - TEMPERATURE] Found {coolingPeriods.Count} cooling periods");
                }
                else if (isHumiditySensor)
                {
                    coolingPeriods = CoolingCycleDetector.FindAllCoolingPeriods(bucketPairs, "humidity");
                    Console.WriteLine($"[Sensor: {sensor.sensor_name} - HUMIDITY] Found {coolingPeriods.Count} cooling periods");
                }
                else
                {
                    coolingPeriods = new List<(DateTime Start, DateTime End)>();
                    Console.WriteLine($"[Sensor: {sensor.sensor_name} - UNKNOWN TYPE] No cooling period detection");
                }

                foreach (var cp in coolingPeriods)
                {
                    Console.WriteLine($"  Cooling: {cp.Start:yyyy-MM-dd HH:mm} to {cp.End:yyyy-MM-dd HH:mm}");
                }

                // 4) Rolling CUSUM tracking (สำหรับ detection เท่านั้น)
                var cusumTrack = new List<(DateTime Ts, float Avg, float UC, float LC, CusumParams P)>();
                var rollingValues = new List<float>();

                float UC = 0;
                float LC = 0;
                CusumParams? prevParams = null;

                foreach (var b in bucket)
                {
                    rollingValues.Add(b.Avg);
                    if (rollingValues.Count > ROLLING_WINDOW_MINUTES)
                        rollingValues.RemoveAt(0);

                    var p = RollingCusum.ComputeRollingParams(rollingValues, ROLLING_WINDOW_MINUTES, isHumiditySensor);

                    if (p == null)
                    {
                        cusumTrack.Add((b.Ts, b.Avg, 0f, 0f, RollingCusum.Dummy));
                        continue;
                    }

                    // ถ้า baseline เปลี่ยนมากเกินไป → reset CUSUM (สำหรับ detection)
                    if (prevParams != null)
                    {
                        float meanChange = Math.Abs(p.Mean - prevParams.Mean) / Math.Max(0.1f, prevParams.Mean);
                        float sigmaChange = Math.Abs(p.Sigma - prevParams.Sigma) / Math.Max(0.1f, prevParams.Sigma);

                        if (meanChange > 0.15f || sigmaChange > 0.15f)
                        {
                            UC = 0;
                            LC = 0;
                        }
                    }

                    float diff = b.Avg - p.Mean;

                    UC = Math.Max(0, UC + diff - p.K);
                    LC = Math.Min(0, LC + diff + p.K);

                    cusumTrack.Add((b.Ts, b.Avg, UC, LC, p));
                    prevParams = p;
                }

                // 5) DETECT anomaly และรวม event ที่ใกล้กัน
                var rawAnomalies = new List<(DateTime Ts, string Type)>();

                DateTime? lastEventTime = null;

                // Event gap ขึ้นกับประเภท sensor
                TimeSpan minEventGap;
                if (isHumiditySensor)
                {
                    minEventGap = TimeSpan.FromMinutes(60); // Humidity ต้องห่างกัน 90 นาที
                }
                else if (isTemperatureSensor)
                {
                    minEventGap = TimeSpan.FromMinutes(60); // Temperature ต้องห่างกัน 60 นาที
                }
                else
                {
                    minEventGap = TimeSpan.FromMinutes(60); // Default
                }

                bool isInUpRun = false;
                bool isInDownRun = false;
                DateTime? runStartTime = null;

                for (int i = 0; i < cusumTrack.Count; i++)
                {
                    var c = cusumTrack[i];

                    // baseline ยังไม่พร้อม
                    if (ReferenceEquals(c.P, RollingCusum.Dummy))
                        continue;

                    // ไม่ detect ก่อนเวลา start + 6 ชั่วโมง
                    if (c.Ts < start.Value.AddHours(6))
                        continue;

                    // ===== SKIP COOLING CYCLE =====
                    bool inCoolingPeriod = coolingPeriods.Any(p => c.Ts >= p.Start && c.Ts <= p.End);
                    if (inCoolingPeriod)
                    {
                        // ถ้าอยู่ใน cooling cycle ให้ reset run state
                        isInUpRun = false;
                        isInDownRun = false;
                        runStartTime = null;
                        continue;
                    }

                    bool up = c.UC > c.P.Ucl;
                    bool down = c.LC < c.P.Lcl;

                    // ==== RUN RESET LOGIC ====
                    if (!up && !down)
                    {
                        bool nearBaseline = Math.Abs(c.Avg - c.P.Mean) < (0.7f * c.P.Sigma);
                        bool cusumNearZero = c.UC <= 0.5f && c.LC >= -0.5f;

                        if (nearBaseline && cusumNearZero)
                        {
                            if (runStartTime.HasValue && (c.Ts - runStartTime.Value).TotalMinutes > 90)
                            {
                                isInUpRun = false;
                                isInDownRun = false;
                                runStartTime = null;
                            }
                        }
                    }

                    // ==== UP SPIKE DETECTION ====
                    if (up)
                    {
                        if (!isInUpRun)
                        {
                            float threshold = c.P.Mean + (2.5f * c.P.Sigma);

                            if (c.Avg > threshold)
                            {
                                // ตรวจสอบว่าใกล้ event ก่อนหน้าหรือไม่
                                if (!lastEventTime.HasValue || (c.Ts - lastEventTime.Value) >= minEventGap)
                                {
                                    rawAnomalies.Add((c.Ts, "Up"));
                                    lastEventTime = c.Ts;
                                }

                                isInUpRun = true;
                                runStartTime = c.Ts;
                            }
                        }
                    }
                    else
                    {
                        if (isInUpRun && c.Avg > c.P.Mean + c.P.Sigma)
                        {
                            // ยังอยู่ใน up run
                        }
                        else
                        {
                            if (isInUpRun && Math.Abs(c.Avg - c.P.Mean) < c.P.Sigma)
                            {
                                isInUpRun = false;
                                runStartTime = null;
                            }
                        }
                    }

                    // ==== DOWN SPIKE DETECTION ====
                    if (down)
                    {
                        if (!isInDownRun)
                        {
                            float threshold = c.P.Mean - (2.0f * c.P.Sigma);

                            if (c.Avg < threshold)
                            {
                                // ตรวจสอบว่าใกล้ event ก่อนหน้าหรือไม่
                                if (!lastEventTime.HasValue || (c.Ts - lastEventTime.Value) >= minEventGap)
                                {
                                    rawAnomalies.Add((c.Ts, "Down"));
                                    lastEventTime = c.Ts;
                                }

                                isInDownRun = true;
                                runStartTime = c.Ts;
                            }
                        }
                    }
                    else
                    {
                        if (isInDownRun && c.Avg < c.P.Mean - c.P.Sigma)
                        {
                            // ยังอยู่ใน down run
                        }
                        else
                        {
                            if (isInDownRun && Math.Abs(c.Avg - c.P.Mean) < c.P.Sigma)
                            {
                                isInDownRun = false;
                                runStartTime = null;
                            }
                        }
                    }
                }

                // 6) สร้าง events และ windows
                var pendingEvents = new List<SensorEvents>();
                var pendingWindows = new List<SensorAnomalyWindows>();

                foreach (var (ts, type) in rawAnomalies)
                {
                    // หา index ใน cusumTrack
                    int idx = cusumTrack.FindIndex(x => x.Ts == ts);
                    if (idx < 0) continue;

                    var c = cusumTrack[idx];

                    var ev = new SensorEvents
                    {
                        sensor_id = sensor.id,
                        event_type_id = anomalyType.id,
                        timestamp = ts,
                        suggestion = "PENDING...",
                        notification_sent = false
                    };

                    pendingEvents.Add(ev);

                    // ===== FIXED BASELINE CUSUM สำหรับแสดงผล =====
                    var windowStart = ts.AddMinutes(-60);
                    var windowEnd = ts.AddMinutes(5);

                    // ใช้ baseline ตอน event เกิด (fixed)
                    var fixedBaseline = c.P;

                    // คำนวณ CUSUM ใหม่ด้วย fixed baseline
                    var windowData = cusumTrack
                        .Where(x => x.Ts >= windowStart && x.Ts <= windowEnd)
                        .OrderBy(x => x.Ts)
                        .ToList();

                    float fixedUC = 0;
                    float fixedLC = 0;

                    foreach (var w in windowData)
                    {
                        // คำนวณ CUSUM ด้วย fixed baseline
                        float diff = w.Avg - fixedBaseline.Mean;
                        fixedUC = Math.Max(0, fixedUC + diff - fixedBaseline.K);
                        fixedLC = Math.Min(0, fixedLC + diff + fixedBaseline.K);

                        pendingWindows.Add(new SensorAnomalyWindows
                        {
                            anomaly_event_ = ev,
                            timestamp = w.Ts,
                            value = w.Avg,
                            bucket_value = w.Avg,
                            uc_value = fixedUC,      // ใช้ค่า CUSUM ที่คำนวณใหม่
                            lc_value = fixedLC,      // ใช้ค่า CUSUM ที่คำนวณใหม่
                            baseline_mean = fixedBaseline.Mean,
                            baseline_sigma = fixedBaseline.Sigma,
                            k = fixedBaseline.K,
                            ucl = fixedBaseline.Ucl,
                            lcl = fixedBaseline.Lcl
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
                message = "Anomaly backfill completed (Rolling CUSUM with cooling cycle exclusion)",
                sensors_processed = sensors.Count,
                total_anomalies = totalEvents,
                summary = summary
            };
        }
    }

    public static class RollingCusum
    {
        public static readonly CusumParams Dummy = new CusumParams
        {
            Mean = 0,
            Sigma = 1,
            K = 0.5f,
            Ucl = 999,
            Lcl = -999
        };

        public static CusumParams? ComputeRollingParams(List<float> window, int rollingWindowMinutes, bool isHumiditySensor)
        {
            if (window.Count < rollingWindowMinutes)
                return null;

            float mean = window.Average();
            float sigma = (float)Math.Sqrt(window.Select(v => Math.Pow(v - mean, 2)).Average());
            if (sigma < 0.1f) sigma = 0.1f;

            float k = (isHumiditySensor ? 1.3f : 0.5f) * sigma;
            float h = (isHumiditySensor ? 5.0f : 4.0f) * sigma;

            return new CusumParams
            {
                Mean = mean,
                Sigma = sigma,
                K = k,
                Ucl = h,
                Lcl = -h
            };
        }
    }

    public static class CoolingCycleDetector
    {
        // หา cooling cycle periods ทั้งหมดในข้อมูล
        public static List<(DateTime Start, DateTime End)> FindAllCoolingPeriods(List<(DateTime Ts, float Avg)> bucket, string sensorType = "temperature")
        {
            var periods = new List<(DateTime Start, DateTime End)>();

            Console.WriteLine($"[CoolingCycleDetector] Analyzing {bucket.Count} data points for {sensorType}...");

            if (sensorType.ToLower() == "humidity")
            {
                return FindHumidityCoolingPeriods(bucket);
            }

            // สำหรับ Temperature
            for (int i = 20; i < bucket.Count - 20; i++)
            {
                float curr = bucket[i].Avg;

                // จุดต่ำสุดต้องอยู่ในช่วง 15.5–19°C
                if (curr < 15.5f || curr > 19f)
                    continue;

                // ค้นหา "start of dip" ย้อนหลัง: หาจุดที่อุณหภูมิ > 20.5°C
                int start = i;
                int consecutiveHighCount = 0;
                while (start > 0)
                {
                    if (bucket[start].Avg >= 20.5f)
                    {
                        consecutiveHighCount++;
                        if (consecutiveHighCount >= 5)
                            break;
                    }
                    else
                    {
                        consecutiveHighCount = 0;
                    }
                    start--;
                }

                if (start == 0) continue;

                DateTime startTs = bucket[start].Ts;

                // ค้นหา "end of dip" ไปข้างหน้า: หาจุดที่อุณหภูมิ > 20.5°C
                int end = i;
                consecutiveHighCount = 0;
                while (end < bucket.Count)
                {
                    if (bucket[end].Avg >= 20.5f)
                    {
                        consecutiveHighCount++;
                        if (consecutiveHighCount >= 5)
                            break;
                    }
                    else
                    {
                        consecutiveHighCount = 0;
                    }
                    end++;
                }

                if (end >= bucket.Count)
                    continue;

                DateTime endTs = bucket[end].Ts;
                var duration = endTs - startTs;

                if (duration.TotalHours >= 3.0 && duration.TotalHours <= 12)
                {
                    float maxBefore = bucket.Skip(Math.Max(0, start - 60)).Take(60).Max(b => b.Avg);
                    float minDuring = bucket.Skip(start).Take(end - start + 1).Min(b => b.Avg);
                    float dropAmount = maxBefore - minDuring;

                    Console.WriteLine($"[Potential Cooling] Time: {startTs:MM-dd HH:mm} to {endTs:MM-dd HH:mm}, " +
                                    $"Duration: {duration.TotalHours:F1}h, Drop: {dropAmount:F1}°C, " +
                                    $"Min: {minDuring:F1}°C, Max before: {maxBefore:F1}°C");

                    if (dropAmount < 2.5f)
                    {
                        Console.WriteLine($"  → Rejected: drop too small ({dropAmount:F1}°C < 2.5°C)");
                        continue;
                    }

                    float maxAfter = bucket.Skip(end).Take(Math.Min(60, bucket.Count - end)).Max(b => b.Avg);
                    if (maxAfter < 20.5f)
                    {
                        Console.WriteLine($"  → Rejected: didn't recover ({maxAfter:F1}°C < 20.5°C)");
                        continue;
                    }

                    bool overlaps = periods.Any(p =>
                        (startTs >= p.Start && startTs <= p.End) ||
                        (endTs >= p.Start && endTs <= p.End) ||
                        (startTs <= p.Start && endTs >= p.End));

                    if (!overlaps)
                    {
                        var extendedStart = startTs.AddMinutes(-120);
                        var extendedEnd = endTs.AddMinutes(90);

                        periods.Add((extendedStart, extendedEnd));

                        Console.WriteLine($"  ✓ ACCEPTED as Temperature Cooling Cycle");
                        Console.WriteLine($"  Extended period: {extendedStart:yyyy-MM-dd HH:mm} to {extendedEnd:yyyy-MM-dd HH:mm}");

                        i = end + 30;
                    }
                }
            }

            Console.WriteLine($"[CoolingCycleDetector] Found {periods.Count} cooling periods");
            return periods;
        }

        // หา cooling periods สำหรับ Humidity
        private static List<(DateTime Start, DateTime End)> FindHumidityCoolingPeriods(List<(DateTime Ts, float Avg)> bucket)
        {
            var periods = new List<(DateTime Start, DateTime End)>();

            // Humidity จะขึ้นสูงตอนแอร์ปิด (cooling cycle)
            // หาจุดที่ humidity สูงผิดปกติ (> 75%)

            for (int i = 20; i < bucket.Count - 20; i++)
            {
                float curr = bucket[i].Avg;

                // จุดสูงสุดต้องอยู่ในช่วง 75-90% (humidity สูง)
                if (curr < 75f || curr > 90f)
                    continue;

                // ค้นหา "start of rise" ย้อนหลัง: หาจุดที่ humidity < 65%
                int start = i;
                int consecutiveLowCount = 0;
                while (start > 0)
                {
                    if (bucket[start].Avg <= 65f)
                    {
                        consecutiveLowCount++;
                        if (consecutiveLowCount >= 5)
                            break;
                    }
                    else
                    {
                        consecutiveLowCount = 0;
                    }
                    start--;
                }

                if (start == 0) continue;

                DateTime startTs = bucket[start].Ts;

                // ค้นหา "end of rise" ไปข้างหน้า: หาจุดที่ humidity < 65%
                int end = i;
                consecutiveLowCount = 0;
                while (end < bucket.Count)
                {
                    if (bucket[end].Avg <= 65f)
                    {
                        consecutiveLowCount++;
                        if (consecutiveLowCount >= 5)
                            break;
                    }
                    else
                    {
                        consecutiveLowCount = 0;
                    }
                    end++;
                }

                if (end >= bucket.Count)
                    continue;

                DateTime endTs = bucket[end].Ts;
                var duration = endTs - startTs;

                // Humidity cooling cycle: 3-12 ชั่วโมง
                if (duration.TotalHours >= 3.0 && duration.TotalHours <= 12)
                {
                    // ต้องขึ้นสูงอย่างน้อย 10%
                    float minBefore = bucket.Skip(Math.Max(0, start - 60)).Take(60).Min(b => b.Avg);
                    float maxDuring = bucket.Skip(start).Take(end - start + 1).Max(b => b.Avg);
                    float riseAmount = maxDuring - minBefore;

                    Console.WriteLine($"[Potential Humidity Cooling] Time: {startTs:MM-dd HH:mm} to {endTs:MM-dd HH:mm}, " +
                                    $"Duration: {duration.TotalHours:F1}h, Rise: {riseAmount:F1}%, " +
                                    $"Max: {maxDuring:F1}%, Min before: {minBefore:F1}%");

                    if (riseAmount < 10f)
                    {
                        Console.WriteLine($"  → Rejected: rise too small ({riseAmount:F1}% < 10%)");
                        continue;
                    }

                    // ต้องกลับมาต่ำ <= 65% หลังจบ cycle
                    float minAfter = bucket.Skip(end).Take(Math.Min(60, bucket.Count - end)).Min(b => b.Avg);
                    if (minAfter > 65f)
                    {
                        Console.WriteLine($"  → Rejected: didn't recover ({minAfter:F1}% > 65%)");
                        continue;
                    }

                    bool overlaps = periods.Any(p =>
                        (startTs >= p.Start && startTs <= p.End) ||
                        (endTs >= p.Start && endTs <= p.End) ||
                        (startTs <= p.Start && endTs >= p.End));

                    if (!overlaps)
                    {
                        // Humidity: extend -120 นาที และ +90 นาที
                        var extendedStart = startTs.AddMinutes(-120);
                        var extendedEnd = endTs.AddMinutes(90);

                        periods.Add((extendedStart, extendedEnd));

                        Console.WriteLine($"  ✓ ACCEPTED as Humidity Cooling Cycle");
                        Console.WriteLine($"  Extended period: {extendedStart:yyyy-MM-dd HH:mm} to {extendedEnd:yyyy-MM-dd HH:mm}");

                        i = end + 30;
                    }
                }
            }

            Console.WriteLine($"[CoolingCycleDetector] Found {periods.Count} humidity cooling periods");
            return periods;
        }

        // ใช้เฉพาะตอน detect individual point (deprecated)
        public static bool IsCoolingCycle(List<(DateTime Ts, float Avg)> bucket, int idx)
        {
            if (idx < 10 || idx >= bucket.Count - 10)
                return false;

            float curr = bucket[idx].Avg;

            if (curr < 15f || curr > 19.5f)
                return false;

            int start = idx;
            while (start > 0 && bucket[start].Avg < 21f)
                start--;

            DateTime startTs = bucket[start].Ts;

            int end = idx;
            while (end < bucket.Count && bucket[end].Avg < 21f)
                end++;

            if (end >= bucket.Count)
                return false;

            DateTime endTs = bucket[end].Ts;

            var duration = endTs - startTs;

            if (duration.TotalHours >= 3.0 && duration.TotalHours <= 10)
            {
                if (end < bucket.Count && bucket[end].Avg >= 21f)
                {
                    // ตรวจสอบว่าลงลึกพอ
                    float maxBefore = bucket.Skip(Math.Max(0, start - 30)).Take(30).Max(b => b.Avg);
                    float minDuring = bucket.Skip(start).Take(end - start + 1).Min(b => b.Avg);
                    return (maxBefore - minDuring) >= 2.0f;
                }
            }

            return false;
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
}