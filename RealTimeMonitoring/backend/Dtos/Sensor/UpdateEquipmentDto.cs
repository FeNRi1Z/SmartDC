using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Sensor
{
    public class UpdateEquipmentDto
    {
        public string? equipment_name { get; set; }
        public Guid? room_id { get; set; }
        public EquipmentStatus? status { get; set; }
    }
}