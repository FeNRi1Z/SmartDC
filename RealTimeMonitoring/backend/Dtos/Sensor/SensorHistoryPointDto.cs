using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Sensor
{
    public class SensorHistoryPointDto
    {
        public DateTime timestamp { get; set; }
        public float value { get; set; }
    }
}