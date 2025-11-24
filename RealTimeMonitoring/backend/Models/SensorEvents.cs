using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
   public class SensorEvents
   {
      public Guid id { get; set; } = Guid.NewGuid();
      [ForeignKey("sensor_")]
      public Guid sensor_id { get; set; }
      public Sensors? sensor_ { get; set; }
      [ForeignKey("event_type_")]
      public Guid event_type_id { get; set; }
      public EventTypes? event_type_ { get; set; }
      public string? suggestion { get; set; } = string.Empty;
      public DateTime timestamp { get; set; } = DateTime.Now;
      public bool notification_sent { get; set; } = false;
   }
}