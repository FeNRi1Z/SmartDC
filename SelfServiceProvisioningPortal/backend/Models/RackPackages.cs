using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
    public class RackPackages
    {
        public Guid id { get; set; } = Guid.NewGuid();

        public Guid rack_id { get; set; }
        public Racks? rack_ { get; set; }
        public Guid packages_id { get; set; }
        public ServicePackages? packages_ { get; set; }

    }
}