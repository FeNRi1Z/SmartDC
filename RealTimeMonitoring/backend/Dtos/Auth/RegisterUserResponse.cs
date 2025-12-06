using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Auth
{
    public class RegisterUserResponse
    {
        public Guid id { get; set; }
        public string username { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
    }
}