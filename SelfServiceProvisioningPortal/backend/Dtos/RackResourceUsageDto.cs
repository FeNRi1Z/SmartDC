using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos
{
    public class RackResourceUsageDto
    {
        public string rack_name { get; set; } = string.Empty;
        public List<GetResourceUsageDto>? resource_usage_ { get; set; }
    }
}