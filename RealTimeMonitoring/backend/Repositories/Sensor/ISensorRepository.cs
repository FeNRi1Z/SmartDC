using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Repositories.Sensor
{
    public interface ISensorRepository
    {
        Task<IEnumerable<LookupDto>> GetEquipmentTypesAsync();
        Task<IEnumerable<GetEquipments>> GetEquipmentsAsync();
        Task<Equipments?> GetEquipmentByIdAsync(Guid id);
        Task AddEquipmentAsync(Equipments equipment);
        Task UpdateEquipmentAsync(Equipments equipment);
        Task UpdateSensorAsync(Sensors sensor);
        Task<IEnumerable<LookupDto>> GetSensorTypesAsync();
        Task<Sensors?> GetSensorByIdAsync(Guid id);
        Task<EquipmentTypes?> GetEquipmentTypeByIdAsync(Guid id);
        Task<SensorTypes?> GetSensorTypeByIdAsync(Guid id);

        // Event
        Task<List<SensorEventDto>> GetSensorEventsAsync();
        Task<List<CusumPlotDto>> GetCusumPlotAsync(Guid eventId);

        // Monitoring
        Task<List<SensorHistoryPointDto>> GetSensorHistoryAsync(Guid id, SensorHistoryQueryDto dto);

        // Alert
        Task<List<UsersAlertDto>> GetUsersAlertAsync();
        Task UpdateUsersAlertAsync(List<UpdateUserAlertDto> dtoList);
    }
}