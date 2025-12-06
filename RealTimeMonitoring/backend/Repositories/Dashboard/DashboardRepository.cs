using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Repositories.Dashboard
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly DataContext _context;

        public DashboardRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<double?> GetAverageValueAsync(string sensorTypeKey, DateTime from, DateTime to)
        {
            return await _context.SensorData
                .Where(d => d.timestamp >= from && d.timestamp <= to)
                .Where(d => d.sensor_ != null &&
                            d.sensor_.sensor_type_ != null &&
                            d.sensor_.sensor_type_.type_name == sensorTypeKey)
                .AverageAsync(d => (double?)d.value);
        }

        public async Task<List<TimeSeriesPoint>> GetDailyAverageAsync(string sensorTypeKey, DateTime from, DateTime to)
        {
            var query = await _context.SensorData
                .Where(d => d.timestamp >= from && d.timestamp <= to)
                .Where(d => d.sensor_ != null &&
                            d.sensor_.sensor_type_ != null &&
                            d.sensor_.sensor_type_.type_name == sensorTypeKey)
                .GroupBy(d => d.timestamp.Date)
                .Select(g => new TimeSeriesPoint
                {
                    Date = g.Key,
                    Average = g.Average(x => (double)x.value)
                })
                .OrderBy(x => x.Date)
                .ToListAsync();

            return query;
        }

        public async Task<int> GetTotalUsersAsync()
        {
            return await _context.Users.CountAsync();
        }

        public async Task<int> GetNewUsersAsync(DateTime from, DateTime to)
        {
            return await _context.Users
                .Where(u => u.created_at >= from && u.created_at <= to)
                .CountAsync();
        }

        public async Task<List<string>> GetRecentEventMessagesAsync(int take = 10)
        {
            // คุณปรับ logic แปลง event เป็นข้อความตรงนี้ได้ตาม schema จริง
            var events = await _context.SensorEvents
                .Include(e => e.sensor_)
                .Include(e => e.event_type_)
                .OrderByDescending(e => e.timestamp)
                .Take(take)
                .ToListAsync();

            var list = new List<string>();

            foreach (var ev in events)
            {
                var sensorName = ev.sensor_?.sensor_name ?? ev.sensor_?.sensor_name ?? $"Sensor {ev.sensor_id}";
                var eventType = ev.event_type_?.type_name ?? "Event";
                var message = $"{eventType} on {sensorName} at {ev.timestamp:yyyy-MM-dd HH:mm}";
                list.Add(message);
            }

            return list;
        }
    }
}