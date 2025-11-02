using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
    public class AlertUser
    {
        public Guid id { get; set; } = Guid.NewGuid();
        public Users? user_ { get; set; }
        public SensorTypes? sensor_type_ { get; set; }
        public DateTime created_at { get; set; } = DateTime.Now;
        public DateTime updated_at { get; set; } = DateTime.Now;
    }
}