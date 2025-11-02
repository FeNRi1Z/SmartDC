using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
    public class ReportTemplate
    { 
        public Guid id { get; set; } = Guid.NewGuid();

        public string report_name { get; set; } = string.Empty;
        public DateTime created_at { get; set; } = DateTime.Now;
        public DateTime updated_at { get; set; } = DateTime.Now;
        public DateTime? deleted_at { get; set; }
    }
}