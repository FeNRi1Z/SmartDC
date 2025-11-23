using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Sensor
{
    public class CusumPlotDto
    {
        public DateTime timestamp { get; set; }
        public float value { get; set; }
        public float bucket_value { get; set; }

        public float uc { get; set; }
        public float lc { get; set; }

        public float baseline_mean { get; set; }
        public float ucl { get; set; }
        public float lcl { get; set; }
    }
}