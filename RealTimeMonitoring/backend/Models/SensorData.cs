using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
   public class SensorData
   {
      public Guid id { get; set; } = Guid.NewGuid();
      [ForeignKey("sensor_")]
      public Guid sensor_id { get; set; }
      public Sensors? sensor_ { get; set; }
      public float value { get; set; }
      public DateTime timestamp { get; set; } = DateTime.Now;
   }
}