using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.Sensor
{
    public interface ISensorService
    {
        Task<ServiceResponse<List<GetAllEquipmentDto>>> GetAllEquipments();
    }
}