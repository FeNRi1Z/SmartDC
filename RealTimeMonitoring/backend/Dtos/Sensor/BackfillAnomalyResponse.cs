using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Sensor
{
    public class BackfillAnomalySummaryItem
    {
        public Guid sensor_id { get; set; }
        public string sensor_name { get; set; } = string.Empty;
        public string sensor_type { get; set; } = string.Empty;
        public int anomalies { get; set; }
    }

    public class BackfillAnomalyResponse
    {
        public string message { get; set; } = string.Empty;
        public int sensors_processed { get; set; }
        public int total_anomalies { get; set; }
        public List<BackfillAnomalySummaryItem> summary { get; set; } = new();
    }
}