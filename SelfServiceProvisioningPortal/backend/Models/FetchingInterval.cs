using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
    public class FetchingInterval
    {
        public Guid id { get; set; } = Guid.NewGuid();

        public int interval { get; set; }
        public Users? updated_by_ { get; set; }
        public DateTime created_at { get; set; } = DateTime.Now;
        public DateTime updated_at { get; set; } = DateTime.Now;
    }
}