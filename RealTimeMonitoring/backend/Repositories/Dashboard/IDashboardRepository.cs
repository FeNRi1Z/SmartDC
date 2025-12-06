using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Repositories.Dashboard
{
    public class TimeSeriesPoint
    {
        public DateTime Date { get; set; }
        public double Average { get; set; }
    }
    public interface IDashboardRepository
    {
        Task<double?> GetAverageValueAsync(string sensorTypeKey, DateTime from, DateTime to);
        Task<List<TimeSeriesPoint>> GetDailyAverageAsync(string sensorTypeKey, DateTime from, DateTime to);
        Task<int> GetTotalUsersAsync();
        Task<int> GetNewUsersAsync(DateTime from, DateTime to);
        Task<List<string>> GetRecentEventMessagesAsync(int take = 10);
    }
}