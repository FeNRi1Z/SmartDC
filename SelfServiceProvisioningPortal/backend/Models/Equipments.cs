using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Models
{
    public class Equipments
    {
        public Guid id { get; set; } = Guid.NewGuid();
        public string equipment_name { get; set; } = string.Empty;
        public EquipmentTypes? equipment_type_ { get; set; }
        public Guid? room_id { get; set; }
        public Rooms? room_ { get; set; }
        public EquipmentStatus status { get; set; } = EquipmentStatus.active;
        public string ip_address { get; set; } = string.Empty;
        public string? unit_id { get; set; } = string.Empty;
        public DateTime created_at { get; set; } = DateTime.Now;
        public DateTime updated_at { get; set; } = DateTime.Now;
        public DateTime? deleted_at { get; set; }
        public ICollection<Sensors> sensors_ { get; set; } = new List<Sensors>();
    }
}