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
    [Route("api/[controller]")]
    public class SensorController : ControllerBase
    {
        private readonly ISensorService _sensorService;
        public SensorController(ISensorService sensorService)
        {
            _sensorService = sensorService;
        }

        [HttpGet("equipments")]
        public async Task<ActionResult<ServiceResponse<List<GetEquipments>>>> GetAllEquipments()
        {
            var response = await _sensorService.GetAllEquipments();
            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        [HttpPost("equipment")]
        public async Task<ActionResult<ServiceResponse<string>>> AddEquipment([FromBody] AddEquipmentDto dto)
        {
            var result = await _sensorService.AddEquipmentAsync(dto);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("equipment-types")]
        public async Task<ActionResult<ServiceResponse<List<LookupDto>>>> GetEquipmentTypes()
        {
            var response = await _sensorService.GetEquipmentTypesAsync();
            return Ok(response);
        }

        [HttpGet("sensor-types")]
        public async Task<ActionResult<ServiceResponse<List<LookupDto>>>> GetSensorTypes()
        {
            var response = await _sensorService.GetSensorTypesAsync();
            return Ok(response);
        }
    }
}