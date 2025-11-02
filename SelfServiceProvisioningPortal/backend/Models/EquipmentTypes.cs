using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
    public class EquipmentTypes
    {
        public Guid id { get; set; } = Guid.NewGuid();
        public string type_name { get; set; } = string.Empty;
    }
}