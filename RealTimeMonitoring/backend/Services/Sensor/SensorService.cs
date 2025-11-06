using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.Sensor
{
    public class SensorService : ISensorService
    {
        private readonly ISensorRepository _sensorRepository;
        private readonly IRoomRepository _roomRepository;
        public SensorService(ISensorRepository sensorRepository, IRoomRepository roomRepository)
        {
            _sensorRepository = sensorRepository;
            _roomRepository = roomRepository;
        }

        public async Task<ServiceResponse<string>> AddEquipmentAsync(AddEquipmentDto dto)
        {
            var response = new ServiceResponse<string>();

            if (dto.sensors == null || dto.sensors.Count == 0)
            {
                response.Success = false;
                response.Message = "Equipment must have at least one sensor.";
                return response;
            }

            try
            {
                var equipmentType = await _sensorRepository.GetEquipmentTypeByIdAsync(dto.equipment_type_id);
                var room = await _roomRepository.GetRoomByIdAsync(dto.room_id);

                if (equipmentType == null || room == null)
                {
                    response.Success = false;
                    response.Message = "Invalid equipment type or room.";
                    return response;
                }

                var newEquipment = new Equipments
                {
                    equipment_name = dto.equipment_name,
                    equipment_type_ = equipmentType,
                    room_ = room,
                    ip_address = dto.ip_address,
                    unit_id = dto.unit_id,
                };

                foreach (var s in dto.sensors)
                {
                    var sensorType = await _sensorRepository.GetSensorTypeByIdAsync(s.sensor_type_id);
                    if (sensorType == null)
                        continue;

                    var sensor = new Sensors
                    {
                        sensor_name = s.sensor_name,
                        sensor_type_ = sensorType,
                        register = s.register,
                        func_code = s.func_code,
                        read_num = s.read_num
                    };

                    newEquipment.sensors_.Add(sensor);
                }

                await _sensorRepository.AddEquipmentAsync(newEquipment);

                response.Success = true;
                response.Data = "Equipment added successfully.";
                response.Message = "Equipment created successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Error adding equipment: {ex.Message}";
                if (ex.InnerException != null)
                    response.Message += $" | Inner: {ex.InnerException.Message}";
            }
            return response;
        }

        public async Task<ServiceResponse<List<GetEquipments>>> GetAllEquipments()
        {
            var response = new ServiceResponse<List<GetEquipments>>();

            try
            {
                var equipments = await _sensorRepository.GetAllEquipmentsAsync();

                if (equipments == null || !equipments.Any())
                {
                    response.Success = true;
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

        public async Task<ServiceResponse<List<LookupDto>>> GetEquipmentTypesAsync()
        {
            var response = new ServiceResponse<List<LookupDto>>();
            response.Data = (await _sensorRepository.GetEquipmentTypesAsync()).ToList();
            return response;
        }

        public async Task<ServiceResponse<List<LookupDto>>> GetSensorTypesAsync()
        {
            var response = new ServiceResponse<List<LookupDto>>();
            response.Data = (await _sensorRepository.GetSensorTypesAsync()).ToList();
            return response;
        }
    }
}