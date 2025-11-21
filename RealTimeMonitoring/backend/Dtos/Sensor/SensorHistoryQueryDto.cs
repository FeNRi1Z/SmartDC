using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Sensor
{
    public class SensorHistoryQueryDto
    {
        public DateTime start { get; set; }
        public DateTime end { get; set; }
        public string bucket { get; set; } = "1 minute";
    }
}