using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services.Reports
{
    public interface IReportRenderService
    {
        Task<double?> GetAvgAsync(string sensorType, DateTime start, DateTime end);
        Task<(double? Min, double? Max)> GetMinMaxAsync(string sensorType, DateTime start, DateTime end);
        Task<EventSummaryResult> GetEventSummaryAsync(DateTime start, DateTime end);
        string FormatRange(DateTime start, DateTime end, string format);
    }
    public class ReportRenderService : IReportRenderService
    {
        private readonly DataContext _context;

        public ReportRenderService(DataContext context)
        {
            _context = context;
        }

        // AVG
        public async Task<double?> GetAvgAsync(string sensorType, DateTime start, DateTime end)
        {
            var avg = await _context.SensorData
                        .Include(s => s.sensor_)
                            .ThenInclude(t => t!.sensor_type_)
                        .Where(s =>
                            s.sensor_ != null &&
                            s.sensor_.sensor_type_!.type_name == sensorType &&
                            s.timestamp >= start &&
                            s.timestamp <= end
                        )
                        .AverageAsync(s => (double?)s.value);
            return avg.HasValue ? Math.Round(avg.Value, 2) : null;
        }

        // MIN–MAX
        public async Task<(double? Min, double? Max)> GetMinMaxAsync(string sensorType, DateTime start, DateTime end)
        {
            var query = _context.SensorData
                .Include(s => s.sensor_)
                    .ThenInclude(t => t!.sensor_type_)
                .Where(s =>
                    s.sensor_ != null &&
                    s.sensor_.sensor_type_!.type_name == sensorType &&
                    s.timestamp >= start &&
                    s.timestamp <= end
                );

            var list = await query.ToListAsync();

            if (list.Count == 0)
                return (null, null);

            double? min = Math.Round(list.Min(x => (double?)x.value)!.Value, 2);
            double? max = Math.Round(list.Max(x => (double?)x.value)!.Value, 2);

            return (min, max);
        }

        // Event Summary
        public async Task<EventSummaryResult> GetEventSummaryAsync(DateTime start, DateTime end)
        {
            var query = _context.SensorEvents
                .Where(e => e.timestamp >= start && e.timestamp <= end);

            return new EventSummaryResult
            {
                CriticalHigh = await query.CountAsync(e => e.event_type_!.type_name == "Critical High"),
                CriticalLow = await query.CountAsync(e => e.event_type_!.type_name == "Critical Low"),
                Normal = await query.CountAsync(e => e.event_type_!.type_name == "Normal"),
                Anomaly = await query.CountAsync(e => e.event_type_!.type_name == "Anomaly")
            };
        }

        public string FormatRange(DateTime start, DateTime end, string format)
        {
            string F(DateTime d) => format switch
            {
                "full" => d.ToString("dd/MM/yyyy HH:mm"),
                "date" => d.ToString("dd/MM/yyyy"),
                "short" => d.ToString("dd MMM yyyy"),
                "long" => d.ToString("dd MMMM yyyy"),
                _ => d.ToString("dd/MM/yyyy")
            };

            return $"{F(start)} - {F(end)}";
        }
    }

    public class EventSummaryResult
    {
        public int CriticalHigh { get; set; }
        public int CriticalLow { get; set; }
        public int Normal { get; set; }
        public int Anomaly { get; set; }
    }
}
