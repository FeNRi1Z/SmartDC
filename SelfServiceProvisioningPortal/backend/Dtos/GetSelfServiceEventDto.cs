using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos
{
    public class GetSelfServiceEventDto
    {
        public GetRackDto? rack_ { get; set; }

        public GetServicePackageDto? from_package_ { get; set; }

        public GetServicePackageDto? to_package_ { get; set; }

        public EventStatus status { get; set; } = EventStatus.Pending;

        public DateTime timestamp { get; set; } = DateTime.Now;
    }
}