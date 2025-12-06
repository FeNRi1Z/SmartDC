using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
   public class ServicePackages
   {
      public Guid id { get; set; } = Guid.NewGuid();
      [ForeignKey("service_type_")]
      public Guid service_type_id { get; set; }
      public ServiceTypes? service_type_ { get; set; }

      public string package_name { get; set; } = string.Empty;

      public string package_details { get; set; } = string.Empty;

      public string value { get; set; } = string.Empty;

      public float price { get; set; } = 0;

      public DateTime created_at { get; set; } = DateTime.Now;
      public DateTime updated_at { get; set; } = DateTime.Now;
      public DateTime? deleted_at { get; set; }
   }
}