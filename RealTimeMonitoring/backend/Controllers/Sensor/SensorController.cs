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

        [HttpGet("GetAllEquipments")]
        public async Task<ActionResult<ServiceResponse<List<GetAllEquipmentDto>>>> GetAllEquipments()
        {
            var response = await _sensorService.GetAllEquipments();

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }
    }
}