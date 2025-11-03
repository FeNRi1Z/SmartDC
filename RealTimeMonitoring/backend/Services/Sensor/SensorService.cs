using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.Sensor
{
    public class SensorService : ISensorService
    {
        private readonly ISensorRepository _sensorRepository;
        public SensorService(ISensorRepository sensorRepository)
        {
            _sensorRepository = sensorRepository;
        }
        public async Task<ServiceResponse<List<GetAllEquipmentDto>>> GetAllEquipments()
        {
            var response = new ServiceResponse<List<GetAllEquipmentDto>>();

            try
            {
                var equipments = await _sensorRepository.GetAllEquipmentsAsync();

                if (equipments == null || !equipments.Any())
                {
                    response.Success = false;
                    response.Message = "No equipments found.";
                    return response;
                }

                response.Data = equipments.ToList();
                response.Message = "Equipments retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Error fetching equipments: " + ex.Message;
            }

            return response;
        }
    }
}