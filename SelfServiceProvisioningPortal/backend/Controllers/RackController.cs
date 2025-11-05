using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.Services.RackService;
using backend.Services.SShService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RackController : ControllerBase
    {
        private readonly IRackService _rackService;
        private readonly ISShService _sshService;
        public RackController(IRackService rackService, ISShService sshService)
        {
            _rackService = rackService;
            _sshService = sshService;
        }
        [HttpGet("GetRacksByType")]
        public async Task<ActionResult<ServiceResponse<List<RackEventStatusDto>>>> GetRacksByType(string type)
        {
            return Ok(await _rackService.GetRacksByType(type));
        }
        [HttpPost("ExecuteSShCommand")]
        public async Task<ActionResult<ServiceResponse<string>>> ExecuteSShCommand(string host, string username, string password, string description, string interfaceName)
        {
            return Ok(await _sshService.ExecuteSShCommand(host, username, password, description, interfaceName));
        }
        [HttpGet("GetAllServicePackages")]
        public async Task<ActionResult<ServiceResponse<List<GetServicePackageDto>>>> GetAllServicePackages()
        {
            return Ok(await _rackService.GetAllServicePackages());
        }
        [HttpGet("GetPackageByRackName")]
        public async Task<ActionResult<ServiceResponse<GetRackPackageDto>>> GetPackageByRackName(string rackName, string serviceType)
        {
            return Ok(await _rackService.GetPackageByRackName(rackName, serviceType));
        }
        [HttpPost("ChangePackage")]
        public async Task<ActionResult<ServiceResponse<GetSelfServiceEventDto>>> ChangePackage(string rackName, string newPackageName, string serviceType)
        {
            return Ok(await _rackService.ChangePackage(rackName, newPackageName, serviceType));
        }

    }
}