using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
    public class Users
    {
        public Guid id { get; set; } = Guid.NewGuid();

        public string email { get; set; } = string.Empty;

        public string username { get; set; } = string.Empty;

        public byte[] password_hash { get; set; } = new byte[0];
        public byte[] password_salt { get; set; } = new byte[0];

        public string first_name { get; set; } = string.Empty;

        public string last_name { get; set; } = string.Empty;

        public UserRole role { get; set; } = UserRole.client;

        public string address { get; set; } = string.Empty;

        public string post_code { get; set; } = string.Empty;

        public string phone { get; set; } = string.Empty;

        public string line_oa_id { get; set; } = string.Empty;

        public string telegram_id { get; set; } = string.Empty;

        public DateTime created_at { get; set; } = DateTime.Now;
        public DateTime updated_at { get; set; } = DateTime.Now;
    }
}