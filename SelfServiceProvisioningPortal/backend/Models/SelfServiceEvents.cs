using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
    public class SelfServiceEvents
    {
        public Guid id { get; set; } = Guid.NewGuid();

        public Users? user_ { get; set; }

        public ServicePackages? from_package_ { get; set; }

        public ServicePackages? to_package_ { get; set; }

        public EventStatus status { get; set; } = EventStatus.Pending;

        public DateTime timestamp { get; set; } = DateTime.Now;
    }
}