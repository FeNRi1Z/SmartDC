using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.Sensor
{
    public interface ISensorService
    {
        Task<ServiceResponse<List<GetEquipments>>> GetAllEquipments();
        Task<ServiceResponse<string>> AddEquipmentAsync(AddEquipmentDto dto);
        Task<ServiceResponse<List<LookupDto>>> GetEquipmentTypesAsync();
        Task<ServiceResponse<List<LookupDto>>> GetSensorTypesAsync();
    }
}