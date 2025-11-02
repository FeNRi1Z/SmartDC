using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
    public class ClientEmails
    {
        public Guid id { get; set; } = Guid.NewGuid();

        public Users? user_ { get; set; }

        public string email { get; set; } = string.Empty;

        public bool is_selected { get; set; } = false;
        public DateTime created_at { get; set; } = DateTime.Now;
        public DateTime updated_at { get; set; } = DateTime.Now;
    }
}