using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
    public class SensorTypes
    {
        public Guid id { get; set; } = Guid.NewGuid();
        public string? data_unit { get; set; } = string.Empty;
        public string type_name { get; set; } = string.Empty;
    }
}