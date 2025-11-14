using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Sensor
{
    public class UpdateSensorDto
    {
        public string? sensor_name { get; set; }
        public Dictionary<string, object>? config { get; set; }
    }
}