using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Repositories.Sensor
{
    public interface ISensorRepository
    {
        Task<IEnumerable<GetEquipments>> GetAllEquipmentsAsync();
        Task AddSensorAsync(Sensors sensor);
        Task AddEquipmentAsync(Equipments equipment);

        Task<IEnumerable<LookupDto>> GetEquipmentTypesAsync();
        Task<IEnumerable<LookupDto>> GetSensorTypesAsync();
        Task<EquipmentTypes?> GetEquipmentTypeByIdAsync(Guid id);
        Task<Rooms?> GetRoomByIdAsync(Guid id);
        Task<SensorTypes?> GetSensorTypeByIdAsync(Guid id);
    }
}