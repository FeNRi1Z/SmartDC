using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos
{
    public class EditRackDto
    {
        public Guid id { get; set; } = Guid.NewGuid();
        public string rack_name { get; set; } = string.Empty;
        public Guid user_id { get; set; }
        public Guid room_id { get; set; }
    }
}