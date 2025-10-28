using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
    public class EquipmentTypes
    {
        public Guid id { get; set; }
        public string type_name { get; set; } = string.Empty;
    }
}