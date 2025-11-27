using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos
{
    public class EditServicePackageDto
    {
         public Guid id { get; set; } = Guid.NewGuid();
        public GetServiceTypeDto? service_type_ { get; set; }

        public string package_name { get; set; } = string.Empty;

        public string package_details { get; set; } = string.Empty;

        public string value { get; set; } = string.Empty;

        public float price { get; set; } = 0;
    }
}