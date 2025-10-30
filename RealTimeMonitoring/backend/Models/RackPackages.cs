using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
   public class RackPackages
   {
      public Guid id { get; set; } = Guid.NewGuid();

      public Racks? rack_ { get; set; }

      public ServicePackages? packages_ { get; set; }

      public ServiceTypes? service_type_ { get; set; }
   }
}