using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos
{
    public class RackAllServiceDto
    {
        public Guid id { get; set; } = Guid.NewGuid();
        public string rack_name { get; set; } = string.Empty;
        public Guid room_id { get; set; }
        public string room_name { get; set; } = string.Empty;
        public string floor { get; set; } = string.Empty;
        public Guid client_id { get; set; }
        public string client_name { get; set; } = string.Empty;
        public GetRackPackageDto? package_bandwidth_ { get; set; }
        public GetRackPackageDto? package_colocation_ { get; set; }
    }
}