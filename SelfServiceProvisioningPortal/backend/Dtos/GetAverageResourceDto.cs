using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos
{
    public class GetAverageResourceDto
    {
        public float average_current_draw_cap { get; set; } = 0;
        public PackageUnits current_draw_cap_unit { get; set; }
        public float average_bandwidth { get; set; } = 0;
        public PackageUnits bandwidth_unit { get; set; }
    }
}