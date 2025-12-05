using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace backend.Dtos.Report
{
    public class UpdateReportTemplateDto
    {
        public string? report_name { get; set; }
        
        [Column(TypeName = "jsonb")]
        public Dictionary<string, object>? layout_json { get; set; }
    }
}