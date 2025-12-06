using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace backend.Dtos.Report
{
    public class CreateReportTemplateDto
    {
        public string report_name { get; set; } = "Untitled Report";

        [Column(TypeName = "jsonb")]
        public Dictionary<string, object>? layout_json { get; set; }
    }
}