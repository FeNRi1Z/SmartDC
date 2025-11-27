using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos
{
    public class RackAllServiceDto
    {
         public GetRackPackageDto? package_bandwidth_ { get; set; }
        public GetRackPackageDto? package_colocation_ { get; set; }
    }
}