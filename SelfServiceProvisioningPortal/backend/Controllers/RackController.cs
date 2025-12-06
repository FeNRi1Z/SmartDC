using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.Services.RackService;
using backend.Services.SShService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using backend.Services.ResourceUsageService;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RackController : ControllerBase
    {
        private readonly IRackService _rackService;
        private readonly ISShService _sshService;
        private readonly IEmailService _emailService;
        private readonly IResourceUsageService _resourceUsageService;
        public RackController(IRackService rackService, ISShService sshService, IEmailService emailService, IResourceUsageService resourceUsageService)
        {
            _rackService = rackService;
            _sshService = sshService;
            _emailService = emailService;
            _resourceUsageService = resourceUsageService;
        }
        [HttpGet("GetAllRacksForUser")]
        public async Task<ActionResult<ServiceResponse<List<RackAllServiceDto>>>> GetAllRacksForUser()
        {
            return Ok(await _rackService.GetAllRacksForUser());
        }
        [HttpGet("GetRacksByType")]
        public async Task<ActionResult<ServiceResponse<List<RackEventStatusDto>>>> GetRacksByType(string type)
        {
            return Ok(await _rackService.GetRacksByType(type));
        }
        [HttpPost("ExecuteSShCommand")]
        public async Task<ActionResult<ServiceResponse<string>>> ExecuteSShCommand([FromBody] SshCommandRequest request)
        {
            var response =await _sshService.ExecuteSShCommand(request);
            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }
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
        [HttpPost("CancelChangePackage")]
        public async Task<ActionResult<ServiceResponse<GetSelfServiceEventDto>>> CancelChangePackage(string rackName, string serviceType)
        {
            return Ok(await _rackService.CancelChangePackage(rackName, serviceType));
        }
        [HttpPost("SendEmailNotification")]
        public async Task SendEmailAsync(SendEmailRequest sendEmailRequest)
        {
            await _emailService.SendEmailAsync(sendEmailRequest);
        }
        [HttpGet("GetResourceUsageByType")]
        public async Task<ActionResult<ServiceResponse<List<RackResourceUsageDto>>>> GetResourceUsageByType(string resourceType, DateTimeOffset? startDate, DateTimeOffset? endDate)
        {
            return Ok(await _resourceUsageService.GetResourceUsageByType(resourceType, startDate, endDate));
        }
        [HttpGet("GetAverageResourceValue")]
        public async Task<ActionResult<ServiceResponse<GetAverageResourceDto>>> GetAverageResourceValue()
        {
            return Ok(await _resourceUsageService.GetAverageResourceValue());
        }
        [HttpGet("GetCurrentBill")]
        public async Task<ActionResult<ServiceResponse<float>>> GetCurrentBill()
        {
            return Ok(await _rackService.GetCurrentBill());
        }
        [HttpGet("GetAllRacks")]
        public async Task<ActionResult<ServiceResponse<List<RackAllServiceDto>>>> GetAllRacks()
        {
            return Ok(await _rackService.GetAllRacks());
        }
        [HttpGet("GetAllRooms")]
        public async Task<ActionResult<ServiceResponse<List<GetRoomDto>>>> GetAllRooms()
        {
            return Ok(await _rackService.GetAllRooms());
        }
        [HttpPost("AddRack")]
         public async Task<ActionResult<ServiceResponse<List<GetRackPackageDto>>>> AddRack([FromBody] AddRackDto newRack)
        {
            return Ok(await _rackService.AddRack(newRack));
        }
        [HttpPut("EditRack")]
        public async Task<ActionResult<ServiceResponse<GetRackDto>>> EditRack([FromBody] EditRackDto updateRack)
        {
            return Ok(await _rackService.EditRack(updateRack));
        }
        [HttpDelete("DeleteRack/{rackId}")]
        public async Task<ActionResult<ServiceResponse<bool>>> DeleteRack([FromRoute] Guid rackId)
        {
            return Ok(await _rackService.DeleteRack(rackId));
        }
    }
}