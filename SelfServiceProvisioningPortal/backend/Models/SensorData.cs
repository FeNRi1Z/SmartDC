using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
    public class SensorData
    {
        public Guid id { get; set; }
        public Sensors? sensor_ { get; set; }
        public float value { get; set; }
        public DateTime timestamp { get; set; } = DateTime.UtcNow;
    }
}