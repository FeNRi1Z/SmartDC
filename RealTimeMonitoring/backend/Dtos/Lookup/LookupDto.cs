using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Lookup
{
    public class LookupDto
    {
        public Guid id { get; set; }
        public string name { get; set; } = string.Empty;
        public string? data_unit { get; set; } // For sensor type
    }
}