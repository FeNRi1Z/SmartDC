using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Sensor
{
    public class UpdateUserAlertDto
    {
        public Guid userId { get; set; }
        public List<Guid> sensorTypes { get; set; } = new();
    }
}