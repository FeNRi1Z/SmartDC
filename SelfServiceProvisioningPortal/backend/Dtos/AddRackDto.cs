using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos
{
    public class AddRackDto
    {
        public string rack_name { get; set; } = string.Empty;
        public Guid user_id { get; set; }
        public Guid room_id { get; set; }
        public Guid? bandwidth_package_id { get; set; }
        public Guid? current_draw_cap_id { get; set; }
    }
}