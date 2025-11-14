using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Sensor
{
    public class GetEquipment
    {
        public Guid id { get; set; }
        public string equipment_name { get; set; } = string.Empty;
        public string equipment_type { get; set; } = string.Empty;
        public string room { get; set; } = string.Empty;
        public string floor { get; set; } = string.Empty;
        public string status { get; set; } = "Active";
        public string ip_address { get; set; } = string.Empty;
        public string unit_id { get; set; } = string.Empty;
        public DateTime updated_at { get; set; }
        public List<GetSensors>? sensors { get; set; }
    }
}