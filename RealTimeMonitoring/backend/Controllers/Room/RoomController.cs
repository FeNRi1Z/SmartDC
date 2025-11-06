using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers.Room
{
    [Authorize]
    [ApiController]
    [Route("api/")]
    public class RoomController : ControllerBase
    {
        private readonly IRoomService _roomService;
        public RoomController(IRoomService roomService)
        {
            _roomService = roomService;

        }

        [HttpGet("rooms")]
        public async Task<ActionResult<ServiceResponse<List<LookupDto>>>> GetRooms()
        {
            var response = await _roomService.GetRoomsAsync();
            return Ok(response);
        }
    }
}