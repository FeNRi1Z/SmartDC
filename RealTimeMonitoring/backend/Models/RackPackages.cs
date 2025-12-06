using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
   public class RackPackages
   {
      public Guid id { get; set; } = Guid.NewGuid();
      [ForeignKey("rack_")]
      public Guid rack_id { get; set; }
      public Racks? rack_ { get; set; }
      [ForeignKey("packages_")]
      public Guid packages_id { get; set; }
      public ServicePackages? packages_ { get; set; }
   }
}