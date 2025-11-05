using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos
{
    public class RackEventStatusDto
    {
        public GetRackPackageDto? rack_package_ { get; set; }
        public GetSelfServiceEventDto? self_service_event_ { get; set; }
    }
}