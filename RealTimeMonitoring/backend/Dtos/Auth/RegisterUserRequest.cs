using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Auth
{
    public class RegisterUserRequest
    {
        public string first_name { get; set; } = string.Empty;
        public string last_name { get; set; } = string.Empty;
        public string username { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public string password { get; set; } = string.Empty;
        public string address { get; set; } = string.Empty;
        public string post_code { get; set; } = string.Empty;
        public string phone { get; set; } = string.Empty;
    }
}