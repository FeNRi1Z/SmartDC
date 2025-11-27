using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos
{
    public class GetResourceUsageDto
    {
         public GetRackDto? rack_ { get; set; }

        public GetServiceTypeDto? service_type_ { get; set; }

        public float volume { get; set; } = 0;

        public DateTime timestamp { get; set; } = DateTime.Now;
    }
}