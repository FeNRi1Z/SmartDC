using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Sensor
{
    public class GetSensors
    {
        public Guid id { get; set; }
        public string sensor_name { get; set; } = string.Empty;
        public string sensor_type { get; set; } = string.Empty;
        public string data_unit { get; set; } = string.Empty;
        public int? register { get; set; }
        public int? func_code { get; set; }
        public int? read_num { get; set; }
        public object? config { get; set; }
    }
}