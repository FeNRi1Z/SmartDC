using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Repositories.Sensor
{
    public interface ISensorRepository
    {
        Task<IEnumerable<GetAllEquipmentDto>> GetAllEquipmentsAsync();
    }
}