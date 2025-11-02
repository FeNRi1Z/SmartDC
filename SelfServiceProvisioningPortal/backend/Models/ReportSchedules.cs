using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
    public class ReportSchedules
    {
        public Guid id { get; set; } = Guid.NewGuid();
        public ReportTemplate? report_ { get; set; }
        public Users? user_ { get; set; }
        public int schedule { get; set; } 
    }
}