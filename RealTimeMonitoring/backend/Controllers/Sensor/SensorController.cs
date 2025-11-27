using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.Services.Sensor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers.Sensor
{
    [Authorize]
    [ApiController]
    [Route("api/")]
    public class SensorController : ControllerBase
    {
        private readonly ISensorService _sensorService;
        public SensorController(ISensorService sensorService)
        {
            _sensorService = sensorService;
        }

        [HttpGet("equipment-types")]
        public async Task<ActionResult<ServiceResponse<List<LookupDto>>>> GetEquipmentTypes()
        {
            var response = await _sensorService.GetEquipmentTypesAsync();
            return Ok(response);
        }
        [HttpGet("equipments")]
        public async Task<ActionResult<ServiceResponse<List<GetEquipments>>>> GetEquipments()
        {
            var response = await _sensorService.GetEquipments();
            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }
        [HttpGet("equipments/{id}")]
        public async Task<ActionResult<ServiceResponse<GetEquipment>>> GetEquipment(Guid id)
        {
            var response = await _sensorService.GetEquipmentByIdAsync(id);
            if (!response.Success)
                return BadRequest(response);
            return Ok(response);
        }
        [HttpPost("equipments")]
        public async Task<ActionResult<ServiceResponse<string>>> AddEquipment([FromBody] AddEquipmentDto dto)
        {
            var result = await _sensorService.AddEquipmentAsync(dto);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }
        [HttpPatch("equipments/{id}")]
        public async Task<ActionResult<ServiceResponse<string>>> UpdateEquipment(Guid id, [FromBody] UpdateEquipmentDto dto)
        {
            var result = await _sensorService.UpdateEquipmentAsync(id, dto);
            if (!result.Success) return BadRequest(result.Message);
            return Ok(result);
        }
        [HttpDelete("equipments/{id}")]
        public async Task<ActionResult<ServiceResponse<string>>> SoftDeleteEquipment(Guid id)
        {
            var response = await _sensorService.SoftDeleteEquipmentAsync(id);
            if (!response.Success)
                return NotFound(response);
            return Ok(response);
        }
        [HttpPatch("sensors/{id}")]
        public async Task<ActionResult<ServiceResponse<string>>> UpdateSensor(Guid id, [FromBody] UpdateSensorDto dto)
        {
            var response = await _sensorService.UpdateSensorAsync(id, dto);
            if (!response.Success) return BadRequest(response);
            return Ok(response);
        }
        [HttpDelete("sensors/{id}")]
        public async Task<ActionResult<ServiceResponse<string>>> SoftDeleteSensor(Guid id)
        {
            var response = await _sensorService.SoftDeleteSensorAsync(id);
            if (!response.Success)
                return NotFound(response);
            return Ok(response);
        }
        [HttpGet("sensor-types")]
        public async Task<ActionResult<ServiceResponse<List<LookupDto>>>> GetSensorTypes()
        {
            var response = await _sensorService.GetSensorTypesAsync();
            return Ok(response);
        }

        // Event
        [HttpGet("sensors/events")]
        public async Task<ActionResult<ServiceResponse<List<SensorEventDto>>>> GetEvents()
        {
            var result = await _sensorService.GetSensorEventsAsync();
            return Ok(result);
        }
        [HttpGet("events/{eventId}/cusum")]
        public async Task<ActionResult<IEnumerable<CusumPlotDto>>> GetCusumPlot(Guid eventId)
        {
            var data = await _sensorService.GetCusumPlotAsync(eventId);
            return Ok(data);
        }

        // Monitoring
        [HttpPost("sensors/{id}/history")]
        public async Task<IActionResult> GetSensorHistory(Guid id, [FromBody] SensorHistoryQueryDto dto)
        {
            var result = await _sensorService.GetSensorHistoryAsync(id, dto);
            return Ok(result);
        }

        // Alert
        [HttpGet("sensors/alerts")]
        public async Task<IActionResult> GetUsersAlert()
        {
            var res = await _sensorService.GetUsersAlertAsync();
            return Ok(res);
        }
        [HttpPost("sensors/alerts")]
        public async Task<IActionResult> UpdateUsersAlert([FromBody] List<UpdateUserAlertDto> dto)
        {
            var res = await _sensorService.UpdateUsersAlertAsync(dto);
            return Ok(res);
        }
    }
}