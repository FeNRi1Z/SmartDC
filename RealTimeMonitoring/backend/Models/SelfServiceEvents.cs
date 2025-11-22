using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Net.Http.Headers;

namespace backend.Models
{
   public class SelfServiceEvents
   {
      public Guid id { get; set; } = Guid.NewGuid();

      [ForeignKey("rack_")]
      public Guid rack_id { get; set; }
      public Racks? rack_ { get; set; }

      public ServicePackages? from_package_ { get; set; }

      public ServicePackages? to_package_ { get; set; }

      public EventStatus status { get; set; } = EventStatus.Pending;

      public DateTime timestamp { get; set; } = DateTime.Now;
      public bool is_read { get; set; } = false;
      public bool is_Processed { get; set; } = false;
   }
}