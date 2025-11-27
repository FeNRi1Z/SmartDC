using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos
{
    public class GetClientEmailDto
    {
        public GetUserDto? user_ { get; set; }

        public string email { get; set; } = string.Empty;

        public bool is_selected { get; set; } = false;
    }
}