using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
    public class SensorEvents
    {
        public Guid id { get; set; } = Guid.NewGuid();
        public Sensors? sensor_ { get; set; }
        public EventTypes? event_type_ { get; set; }
        public string event_details { get; set; } = string.Empty;
        public DateTime timestamp { get; set; } = DateTime.Now;
    }
}