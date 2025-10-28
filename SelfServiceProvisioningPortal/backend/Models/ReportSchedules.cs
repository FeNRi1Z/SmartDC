using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
    public class ReportSchedules
    {
        public Guid id { get; set; }
        public ReportTemplate? report_ { get; set; }
        public Users? user_ { get; set; }
        public int schedule { get; set; } 
    }
}