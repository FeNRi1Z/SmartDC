using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos
{
    public class GetUserDto
    {
        public Guid id { get; set; } = Guid.NewGuid();
        public string email { get; set; } = string.Empty;
        public string username { get; set; } = string.Empty;

        public string first_name { get; set; } = string.Empty;

        public string last_name { get; set; } = string.Empty;

        public string address { get; set; } = string.Empty;

        public string post_code { get; set; } = string.Empty;

        public string phone { get; set; } = string.Empty;

    }
}