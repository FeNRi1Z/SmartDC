using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos
{
    public class GetRoomDto
    {
        public Guid id { get; set; } = Guid.NewGuid();
        public string room_name { get; set; } = string.Empty;

        public string floor { get; set; } = string.Empty;

        public DateTime created_at { get; set; } = DateTime.Now;

        public DateTime updated_at { get; set; } = DateTime.Now;
    }
}