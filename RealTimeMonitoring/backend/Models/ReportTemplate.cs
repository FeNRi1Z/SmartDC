using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace backend.Models
{
   public class ReportTemplate
   {
      public Guid id { get; set; } = Guid.NewGuid();
      public string report_name { get; set; } = string.Empty;

      [Column(TypeName = "jsonb")] 
      public Dictionary<string, object>? layout_json { get; set; }
      public DateTime created_at { get; set; } = DateTime.Now;
      public DateTime updated_at { get; set; } = DateTime.Now;
      public DateTime? deleted_at { get; set; }
   }
}