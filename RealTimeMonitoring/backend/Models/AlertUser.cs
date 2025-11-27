using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
   public class AlertUser
{
    public Guid id { get; set; } = Guid.NewGuid();

   [ForeignKey("user_")]
    public Guid user_id { get; set; }
    public Users? user_ { get; set; }

   [ForeignKey("sensor_type_")]
    public Guid sensor_type_id { get; set; }
    public SensorTypes? sensor_type_ { get; set; }

    public DateTime created_at { get; set; } = DateTime.Now;
}

}