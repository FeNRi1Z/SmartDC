using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Sensor
{
    public class AddSensorDto
    {
        public string sensor_name { get; set; } = string.Empty;
        public Guid sensor_type_id { get; set; }
        public int? register { get; set; }
        public int? func_code { get; set; }
        public int? read_num { get; set; } = 1;
        public Dictionary<string, object>? config { get; set; }
    }
}