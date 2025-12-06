using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Report
{
    public class RenderedReportDto
    {
        public string ReportName { get; set; } = "";
        public List<RenderedElementDto> Elements { get; set; } = new();
    }

    public class RenderedElementDto
    {
        public string Id { get; set; } = "";
        public string Type { get; set; } = "";

        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }

        // data ที่ backend render แล้ว
        public Dictionary<string, object?>? Data { get; set; }
    }
}