using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Dashboard
{
    public class MetricDto
    {
        public string Title { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string Change { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
    }

    public class ChartSeriesDto
    {
        public string Name { get; set; } = string.Empty;
        public List<double> Data { get; set; } = new();
    }

    public class ChartDto
    {
        public string Title { get; set; } = string.Empty;
        public List<string> Categories { get; set; } = new();
        public List<ChartSeriesDto> Series { get; set; } = new();
        public string Color { get; set; } = string.Empty;
    }

    public class ListDto
    {
        public string Title { get; set; } = string.Empty;
        public List<string> Items { get; set; } = new();
    }

    public class DashboardOverviewDto
    {
        // Metrics
        public MetricDto AvgTemperature { get; set; } = new();
        public MetricDto AvgHumidity { get; set; } = new();
        public MetricDto AvgPowerUsage { get; set; } = new();
        public MetricDto ActiveUsers { get; set; } = new();

        // Charts
        public ChartDto TemperatureChart { get; set; } = new();
        public ChartDto PowerChart { get; set; } = new();
        public ChartDto HumidityChart { get; set; } = new();

        // List
        public ListDto RecentEvents { get; set; } = new();
    }
}
