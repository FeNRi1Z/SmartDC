using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json;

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

        public async Task<ServiceResponse<List<LookupDto>>> GetEquipmentTypesAsync()
        {
            var response = new ServiceResponse<List<LookupDto>>();
            response.Data = (await _sensorRepository.GetEquipmentTypesAsync()).ToList();
            return response;
        }
        public async Task<ServiceResponse<List<GetEquipments>>> GetEquipments()
        {
            var response = new ServiceResponse<List<GetEquipments>>();

            try
            {
                var equipments = await _sensorRepository.GetEquipmentsAsync();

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
        public async Task<ServiceResponse<GetEquipment>> GetEquipmentByIdAsync(Guid id)
        {
            var response = new ServiceResponse<GetEquipment>();
            var equipment = await _sensorRepository.GetEquipmentByIdAsync(id);

            if (equipment == null)
            {
                response.Success = false;
                response.Message = "Equipment not found.";
                return response;
            }

            var dto = new GetEquipment
            {
                id = equipment.id,
                equipment_name = equipment.equipment_name,
                equipment_type = equipment.equipment_type_?.type_name ?? string.Empty,
                room = equipment.room_?.room_name ?? string.Empty,
                floor = equipment.room_?.floor ?? string.Empty,
                status = equipment.status.ToString().CapitalizeFirst(),
                ip_address = equipment.ip_address,
                unit_id = equipment.unit_id ?? string.Empty,
                updated_at = equipment.updated_at,
                sensors = equipment.sensors_?.Select(s => new GetSensors
                {
                    id = s.id,
                    sensor_name = s.sensor_name,
                    sensor_type = s.sensor_type_?.type_name ?? string.Empty,
                    data_unit = s.sensor_type_?.data_unit ?? string.Empty,
                    register = s.register,
                    func_code = s.func_code,
                    read_num = s.read_num,
                    config = s.config ?? new Dictionary<string, object>()
                }).ToList()
            };

            response.Success = true;
            response.Data = dto;
            response.Message = "Equipment details retrieved successfully.";
            return response;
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
                        read_num = s.read_num,
                        config = s.config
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
        public async Task<ServiceResponse<string>> UpdateEquipmentAsync(Guid id, UpdateEquipmentDto dto)
        {
            var response = new ServiceResponse<string>();
            var equipment = await _sensorRepository.GetEquipmentByIdAsync(id);

            if (equipment == null)
            {
                response.Success = false;
                response.Message = "Equipment not found.";
                return response;
            }

            if (!string.IsNullOrEmpty(dto.equipment_name))
                equipment.equipment_name = dto.equipment_name;

            if (dto.room_id.HasValue)
                equipment.room_id = dto.room_id.Value;

            if (dto.status.HasValue)
                equipment.status = dto.status.Value;

            equipment.updated_at = DateTime.Now;

            await _sensorRepository.UpdateEquipmentAsync(equipment);

            response.Success = true;
            response.Message = "Equipment updated successfully.";
            return response;
        }
        public async Task<ServiceResponse<string>> SoftDeleteEquipmentAsync(Guid id)
        {
            var response = new ServiceResponse<string>();

            var equipment = await _sensorRepository.GetEquipmentByIdAsync(id);
            if (equipment == null)
            {
                response.Success = false;
                response.Message = "Equipment not found.";
                return response;
            }

            equipment.deleted_at = DateTime.Now;

            // Soft delete sensors under this equipment
            if (equipment.sensors_ != null)
            {
                foreach (var sensor in equipment.sensors_)
                {
                    sensor.deleted_at = DateTime.Now;
                }
            }

            await _sensorRepository.UpdateEquipmentAsync(equipment);

            response.Data = $"Equipment {equipment.equipment_name} has been soft deleted.";
            response.Message = "Soft delete successful.";
            return response;
        }
        public async Task<ServiceResponse<string>> UpdateSensorAsync(Guid id, UpdateSensorDto dto)
        {
            var response = new ServiceResponse<string>();
            var sensor = await _sensorRepository.GetSensorByIdAsync(id);

            if (sensor == null)
            {
                response.Success = false;
                response.Message = "Sensor not found.";
                return response;
            }

            if (!string.IsNullOrWhiteSpace(dto.sensor_name))
                sensor.sensor_name = dto.sensor_name.Trim();

            if (dto.config != null)
            {
                sensor.config = dto.config;
            }

            sensor.updated_at = DateTime.Now;

            await _sensorRepository.UpdateSensorAsync(sensor);

            response.Success = true;
            response.Message = "Sensor name updated successfully.";

            return response;
        }
        public async Task<ServiceResponse<string>> SoftDeleteSensorAsync(Guid id)
        {
            var response = new ServiceResponse<string>();

            var sensor = await _sensorRepository.GetSensorByIdAsync(id);
            if (sensor == null)
            {
                response.Success = false;
                response.Message = "Sensor not found.";
                return response;
            }

            sensor.deleted_at = DateTime.Now;
            await _sensorRepository.UpdateSensorAsync(sensor);

            response.Data = $"Sensor {sensor.sensor_name} has been soft deleted.";
            response.Message = "Soft delete successful.";
            return response;
        }
        public async Task<ServiceResponse<List<LookupDto>>> GetSensorTypesAsync()
        {
            var response = new ServiceResponse<List<LookupDto>>();
            response.Data = (await _sensorRepository.GetSensorTypesAsync()).ToList();
            return response;
        }

        // Event
        public async Task<ServiceResponse<List<SensorEventDto>>> GetSensorEventsAsync()
        {
            var response = new ServiceResponse<List<SensorEventDto>>();

            var data = await _sensorRepository.GetSensorEventsAsync();

            response.Data = data;
            response.Success = true;
            response.Message = "Events loaded";

            return response;
        }
        public async Task<List<CusumPlotDto>> GetCusumPlotAsync(Guid eventId)
        {
            return await _sensorRepository.GetCusumPlotAsync(eventId);
        }


        // Monitoring
        public async Task<ServiceResponse<List<SensorHistoryPointDto>>> GetSensorHistoryAsync(Guid id, SensorHistoryQueryDto dto)
        {
            var response = new ServiceResponse<List<SensorHistoryPointDto>>();

            // validate
            if (id == Guid.Empty)
            {
                response.Success = false;
                response.Message = "Invalid sensorId";
                return response;
            }

            // call repository
            var result = await _sensorRepository.GetSensorHistoryAsync(id, dto);

            response.Data = result;
            return response;
        }

        // Alert
        public async Task<ServiceResponse<List<UsersAlertDto>>> GetUsersAlertAsync()
        {
            var response = new ServiceResponse<List<UsersAlertDto>>();
            response.Data = (await _sensorRepository.GetUsersAlertAsync()).ToList();
            return response;
        }
        public async Task<ServiceResponse<string>> UpdateUsersAlertAsync(List<UpdateUserAlertDto> dtoList)
        {
            var response = new ServiceResponse<string>();
            await _sensorRepository.UpdateUsersAlertAsync(dtoList);
            response.Data = "Updated successfully";
            response.Success = true;
            response.Message = "Alert user updated succesfully";
            return response;
        }
    }
}