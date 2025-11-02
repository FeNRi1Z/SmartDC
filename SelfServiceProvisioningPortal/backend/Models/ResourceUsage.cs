using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
    public class ResourceUsage
    {
        public Guid id { get; set; } = Guid.NewGuid();

        public Racks? rack_ { get; set; }

        public ServiceTypes? service_type_ { get; set; }

        public float volume { get; set; } = 0;

        public DateTime timestamp { get; set; } = DateTime.Now;
    }
}