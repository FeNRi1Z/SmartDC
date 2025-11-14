using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Sensor
{
    public class AddEquipmentDto
    {
        public string equipment_name { get; set; } = string.Empty;
        public Guid equipment_type_id { get; set; }
        public Guid room_id { get; set; }
        public string ip_address { get; set; } = string.Empty;
        public string? unit_id { get; set; } = string.Empty;

        // At least 1 sensor
        public List<AddSensorDto> sensors { get; set; } = new();
    }
}