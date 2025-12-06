using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventController : ControllerBase
    {
        private readonly IEventService _eventService;
        public EventController(IEventService eventService)
        {
            _eventService = eventService;
        }
        [HttpGet("GetAllEventsOfUser")]
        public async Task<ActionResult<ServiceResponse<List<GetSelfServiceEventDto>>>> GetAllEventsOfUser(string sortBy, string sortOrder)
        {
            return Ok(await _eventService.GetAllEventsOfUser(sortBy, sortOrder));
        }
        [HttpPost("MarkEventAsRead")]
        public async Task<ActionResult> MarkEventAsRead(Guid eventId)
        {
            await _eventService.MarkEventAsRead(eventId);
            return NoContent();
        }
        [HttpGet("GetAllEvents")]
        public async Task<ActionResult<ServiceResponse<List<GetSelfServiceEventDto>>>> GetAllEvents()
        {
            return Ok(await _eventService.GetAllEvents());
        }
        [HttpPost("ApproveEvent")]
        public async Task<ActionResult<ServiceResponse<List<GetSelfServiceEventDto>>>> ApproveEvent(Guid eventId,bool isApproved)
        {
            return Ok(await _eventService.ApproveEvent(eventId, isApproved));
        }
    }
}