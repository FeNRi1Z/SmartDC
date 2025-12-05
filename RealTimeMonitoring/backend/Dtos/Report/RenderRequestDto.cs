using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Report
{
    public class RenderRequestDto
    {
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }
}