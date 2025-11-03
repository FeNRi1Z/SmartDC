using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Repositories.Sensor
{
    public class SensorRepository : ISensorRepository
    {
        private readonly DataContext _context;
        public SensorRepository(DataContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<GetAllEquipmentDto>> GetAllEquipmentsAsync()
        {
            return await _context.Equipments
                    .AsNoTracking()
                   .Include(e => e.equipment_type_)
                   .Include(e => e.room_)
                   .Where(e => e.deleted_at == null)
                   .Select(e => new GetAllEquipmentDto
                   {
                       equipmentName = e.equipment_name,
                       equipmentType = e.equipment_type_ != null ? e.equipment_type_.type_name : "Unknown",
                       room = e.room_ != null ? e.room_.room_name : "N/A",
                       floor = e.room_ != null ? e.room_.floor : "-",
                       status = e.status.ToString().CapitalizeFirst(),
                       ip_address = e.ip_address,
                       unit_id = e.unit_id
                   })
                   .ToListAsync();
        }
    }
}