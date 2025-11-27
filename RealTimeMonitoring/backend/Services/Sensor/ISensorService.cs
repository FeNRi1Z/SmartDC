using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.Sensor
{
    public interface ISensorService
    {
        Task<ServiceResponse<List<LookupDto>>> GetEquipmentTypesAsync();
        Task<ServiceResponse<List<GetEquipments>>> GetEquipments();
        Task<ServiceResponse<GetEquipment>> GetEquipmentByIdAsync(Guid id);
        Task<ServiceResponse<string>> AddEquipmentAsync(AddEquipmentDto dto);
        Task<ServiceResponse<string>> UpdateEquipmentAsync(Guid id, UpdateEquipmentDto dto);
        Task<ServiceResponse<string>> SoftDeleteEquipmentAsync(Guid id);
        Task<ServiceResponse<string>> UpdateSensorAsync(Guid id, UpdateSensorDto dto);
        Task<ServiceResponse<string>> SoftDeleteSensorAsync(Guid id);
        Task<ServiceResponse<List<LookupDto>>> GetSensorTypesAsync();

        // Event
        Task<ServiceResponse<List<SensorEventDto>>> GetSensorEventsAsync();
        Task<List<CusumPlotDto>> GetCusumPlotAsync(Guid eventId);

        // Monitoring
        Task<ServiceResponse<List<SensorHistoryPointDto>>> GetSensorHistoryAsync(Guid id, SensorHistoryQueryDto dto);

        // Alert
        Task<ServiceResponse<List<UsersAlertDto>>> GetUsersAlertAsync();
        Task<ServiceResponse<string>> UpdateUsersAlertAsync(List<UpdateUserAlertDto> dtoList);
    }
}