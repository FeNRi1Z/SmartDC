using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models
{
   public class Sensors
   {
      public Guid id { get; set; } = Guid.NewGuid();
      public Equipments? equipment_ { get; set; }
      public string sensor_name { get; set; } = string.Empty;
      public SensorTypes? sensor_type_ { get; set; }
      public int? register { get; set; }
      public int? func_code { get; set; }
      public int? read_num { get; set; } = 1;

      [Column(TypeName = "jsonb")]
      public Dictionary<string, object>? config { get; set; }

      public string last_event_type { get; set; } = "Normal";  
      
      public DateTime created_at { get; set; } = DateTime.Now;
      public DateTime updated_at { get; set; } = DateTime.Now;
      public DateTime? deleted_at { get; set; }
   }
}