using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos
{
    public class GetRackDto
    {
        public Guid id { get; set; } = Guid.NewGuid();
       public string rack_name { get; set; } = string.Empty;

        public GetUserDto? user_ { get; set; }

        public GetRoomDto? room_ { get; set; }

        public DateTime created_at { get; set; } = DateTime.Now;

        public DateTime updated_at { get; set; } = DateTime.Now;

        public DateTime? deleted_at { get; set; }
    }
}