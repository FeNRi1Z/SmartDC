using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace backend.Dtos.Report
{
    public class ReportTemplateDto
    {
        public Guid id { get; set; }
        public string report_name { get; set; } = string.Empty;
        
        [Column(TypeName = "jsonb")]
        public Dictionary<string, object>? layout_json { get; set; }
        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }
    }
}