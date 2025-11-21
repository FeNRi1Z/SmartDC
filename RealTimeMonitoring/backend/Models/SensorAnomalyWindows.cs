using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models
{
    public class SensorAnomalyWindows
    {
        public Guid id { get; set; } = Guid.NewGuid();
        [ForeignKey("anomaly_event_")]
        public Guid anomaly_event_id { get; set; }
        public SensorEvents? anomaly_event_ { get; set; }
        public DateTime timestamp { get; set; }
        public float value { get; set; }
        public float? bucket_value { get; set; }
        public float uc_value { get; set; }
        public float lc_value { get; set; }
        public float baseline_mean { get; set; }
        public float baseline_sigma { get; set; }
        public float k { get; set; }
        public float ucl { get; set; }
        public float lcl { get; set; }
    }
}