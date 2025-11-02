using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Auth
{
    public class LoginResponseDto
    {
        public string token { get; set; } = string.Empty;
        public Guid id { get; set; }
        public string username { get; set; } = string.Empty;
   }
}