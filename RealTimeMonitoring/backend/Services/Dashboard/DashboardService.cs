using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.Dashboard
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _dashboardRepository;

        // สมมติใช้ type_name เหล่านี้ใน SensorTypes (คุณเปลี่ยนได้)
        private const string TemperatureTypeKey = "Temp.";
        private const string HumidityTypeKey = "Humid.";
        private const string PowerTypeKey = "Power";

        public DashboardService(IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        public async Task<DashboardOverviewDto> GetOverviewAsync(DateTime? from = null, DateTime? to = null)
        {
            // ถ้าไม่ส่งช่วงเวลาเข้ามา ให้ใช้ 30 วันล่าสุด
            var end = to ?? DateTime.Now;
            var start = from ?? end.AddDays(-30);

            var previousEnd = start;
            var previousStart = previousEnd.AddDays(-(end - start).TotalDays);

            // ===== Metrics =====
            var avgTempNow = await _dashboardRepository.GetAverageValueAsync(TemperatureTypeKey, start, end);
            var avgTempPrev = await _dashboardRepository.GetAverageValueAsync(TemperatureTypeKey, previousStart, previousEnd);

            var avgHumNow = await _dashboardRepository.GetAverageValueAsync(HumidityTypeKey, start, end);
            var avgHumPrev = await _dashboardRepository.GetAverageValueAsync(HumidityTypeKey, previousStart, previousEnd);

            var avgPowerNow = await _dashboardRepository.GetAverageValueAsync(PowerTypeKey, start, end);
            var avgPowerPrev = await _dashboardRepository.GetAverageValueAsync(PowerTypeKey, previousStart, previousEnd);

            var totalUsersNow = await _dashboardRepository.GetTotalUsersAsync();
            var newUsersPrev = await _dashboardRepository.GetNewUsersAsync(previousStart, previousEnd); // ตัวอย่างเปรียบเทียบ new users ช่วงก่อนหน้า

            var metrics = new DashboardOverviewDto
            {
                AvgTemperature = new MetricDto
                {
                    Title = "Avg. Temperature",
                    Value = avgTempNow.HasValue
                        ? $"{avgTempNow.Value:F2}°C"
                        : "N/A",
                    Change = BuildChangeText(avgTempNow, avgTempPrev, "from last period"),
                    Icon = "device_thermostat"
                },
                AvgHumidity = new MetricDto
                {
                    Title = "Avg. Humidity",
                    Value = avgHumNow.HasValue
                        ? $"{avgHumNow.Value:F2}% RH"
                        : "N/A",
                    Change = BuildChangeText(avgHumNow, avgHumPrev, "from last period"),
                    Icon = "humidity_mid"
                },
                AvgPowerUsage = new MetricDto
                {
                    Title = "Avg. Power Usage",
                    Value = avgPowerNow.HasValue
                        ? $"{avgPowerNow.Value:F2} W"
                        : "N/A",
                    Change = BuildChangeText(avgPowerNow, avgPowerPrev, "from last period"),
                    Icon = "bolt"
                },
                ActiveUsers = new MetricDto
                {
                    Title = "Active Users",
                    Value = totalUsersNow.ToString("N0"),
                    // ตัวอย่าง: เปรียบเทียบกับจำนวนผู้ใช้ใหม่ในช่วงก่อนหน้า
                    Change = $"+{newUsersPrev} since last period",
                    Icon = "person"
                }
            };

            // ===== Charts =====
            var tempSeries = await _dashboardRepository.GetDailyAverageAsync(TemperatureTypeKey, start, end);
            var powerSeries = await _dashboardRepository.GetDailyAverageAsync(PowerTypeKey, start, end);
            var humSeries = await _dashboardRepository.GetDailyAverageAsync(HumidityTypeKey, start, end);

            metrics.TemperatureChart = BuildChartDto(
                "Temperature Overview",
                tempSeries,
                "Temperature (°C)",
                "#EE6666");

            metrics.PowerChart = BuildChartDto(
                "Power Usage Overview",
                powerSeries,
                "Power (W)",
                "#FAC858");

            metrics.HumidityChart = BuildChartDto(
                "Humidity Overview",
                humSeries,
                "Humidity (%RH)",
                "blue");

            // ===== Recent Events =====
            var recentMessages = await _dashboardRepository.GetRecentEventMessagesAsync(6);

            metrics.RecentEvents = new ListDto
            {
                Title = "Recent Events",
                Items = recentMessages
            };

            return metrics;
        }

        private static string BuildChangeText(double? current, double? previous, string suffix)
        {
            if (!current.HasValue || !previous.HasValue || previous == 0)
            {
                return $"– {suffix}";
            }

            var diff = current.Value - previous.Value;
            var percent = (diff / previous.Value) * 100;

            var sign = percent >= 0 ? "+" : "";
            return $"{sign}{percent:F1}% {suffix}";
        }

        private static ChartDto BuildChartDto(
            string title,
            List<TimeSeriesPoint> series,
            string seriesName,
            string color)
        {
            var categories = series
                .Select(p => p.Date.ToString("d MMM"))
                .ToList();

            var data = series
                .Select(p => p.Average)
                .ToList();

            return new ChartDto
            {
                Title = $"{title} ({(series.FirstOrDefault()?.Date.ToString("MMMM, yyyy") ?? "")})",
                Categories = categories,
                Series = new List<ChartSeriesDto>
                {
                    new ChartSeriesDto
                    {
                        Name = seriesName,
                        Data = data
                    }
                },
                Color = color
            };
        }
    }
}