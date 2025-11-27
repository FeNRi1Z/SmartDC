using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpGet("GetAllUsers")]
        public async Task<ActionResult<ServiceResponse<List<GetUserDto>>>> GetAllUsers()
        {
            return Ok(await _userService.GetAllUsers());
        }
        [HttpGet("GetCurrentUser")]
        public async Task<ActionResult<ServiceResponse<GetUserDto>>> GetCurrentUser()
        {
            return Ok(await _userService.GetCurrentUser());
        }
        [HttpPost("SaveUserData")]
        public async Task<ActionResult<ServiceResponse<UpdateUserDto>>> SaveUserData(UpdateUserDto updatedUser)
        {
            return Ok(await _userService.SaveUserData(updatedUser));
        }
        [HttpGet("GetClientEmails")]
        public async Task<ActionResult<ServiceResponse<List<GetClientEmailDto>>>> GetClientEmails()
        {
            return Ok(await _userService.GetClientEmails());
        }
        [HttpPost("AddClientEmail")]
        public async Task<ActionResult<ServiceResponse<List<GetClientEmailDto>>>> AddClientEmail(string newClientEmail)
        {
            return Ok(await _userService.AddClientEmail(newClientEmail));
        }
        [HttpDelete("DeleteClientEmail")]
        public async Task<ActionResult<ServiceResponse<List<GetClientEmailDto>>>> DeleteClientEmail(string clientEmail)
        {
            return Ok(await _userService.DeleteClientEmail(clientEmail));
        }
        [HttpPost("AddSelectedClientEmail")]
        public async Task<ActionResult<ServiceResponse<List<GetClientEmailDto>>>> AddSelectedClientEmail(string selectedEmail)
        {
            return Ok(await _userService.AddSelectedClientEmail(selectedEmail));
        }
    }
}