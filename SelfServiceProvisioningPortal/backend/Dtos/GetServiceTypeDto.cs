using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos
{
    public class GetServiceTypeDto
    {
        public Guid id { get; set; } = Guid.NewGuid();
        public string type_name { get; set; } = string.Empty;

        public PackageUnits unit { get; set; }
    }
}