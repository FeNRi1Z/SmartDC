using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.Services.RackService;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RackController : ControllerBase
    {
        private readonly IRackService _rackService;
        public RackController(IRackService rackService)
        {
            _rackService = rackService;
        }
        [HttpGet("GetAllRacks")]
        public async Task<ActionResult<ServiceResponse<List<GetRackDto>>>> GetAllRacks()
        {
            return Ok(await _rackService.GetAllRacks());
        }
    }
}