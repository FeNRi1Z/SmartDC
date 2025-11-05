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

        public async Task AddEquipmentAsync(Equipments equipment)
        {
            await _context.Equipments.AddAsync(equipment);
            await _context.SaveChangesAsync();
        }

        public Task AddSensorAsync(Sensors sensor)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<GetEquipments>> GetAllEquipmentsAsync()
        {
            return await _context.Equipments
                    .AsNoTracking()
                    .Include(e => e.equipment_type_)
                    .Include(e => e.room_)
                    .Where(e => e.deleted_at == null)
                    .OrderByDescending(e => e.updated_at)
                    .Select(e => new GetEquipments
                    {
                        id = e.id,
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

        public async Task<EquipmentTypes?> GetEquipmentTypeByIdAsync(Guid id)
        {
            return await _context.EquipmentTypes.FindAsync(id);
        }

        public async Task<IEnumerable<LookupDto>> GetEquipmentTypesAsync()
        {
            return await _context.EquipmentTypes
                   .AsNoTracking()
                   .Select(x => new LookupDto
                   {
                       id = x.id,
                       name = x.type_name
                   })
                   .OrderBy(x => x.name)
                   .ToListAsync();
        }

        public async Task<Rooms?> GetRoomByIdAsync(Guid id)
        {
            return await _context.Rooms.FindAsync(id);
        }

        public async Task<SensorTypes?> GetSensorTypeByIdAsync(Guid id)
        {
            return await _context.SensorTypes.FindAsync(id);

        }

        public async Task<IEnumerable<LookupDto>> GetSensorTypesAsync()
        {
            return await _context.SensorTypes
                .AsNoTracking()
                .Select(x => new LookupDto
                {
                    id = x.id,
                    name = x.type_name,
                    data_unit = x.data_unit
                })
                .OrderBy(x => x.name)
                .ToListAsync();
        }
    }
}