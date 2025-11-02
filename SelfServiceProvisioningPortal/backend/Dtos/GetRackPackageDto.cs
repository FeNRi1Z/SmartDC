using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos
{
    public class GetRackPackageDto
    {
        public GetRackDto? rack_ { get; set; }

        public GetServicePackageDto? packages_ { get; set; }

    }
}