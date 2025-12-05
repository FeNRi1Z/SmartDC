using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos
{
    public class AllServicePackageDto
    {
        public List<GetServicePackageDto> bandwidth_package { get; set; }
        public List<GetServicePackageDto> current_draw_cap_package { get; set; }
        public List<GetServiceTypeDto> service_types { get; set; }
    }
}