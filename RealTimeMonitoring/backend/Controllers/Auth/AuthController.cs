using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers.Auth
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<ServiceResponse<Guid>>> Register(UserRegisterDto dto)
        {
            var response = await _authService.Register(dto);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        [HttpPost("login")]
        public async Task<ActionResult<ServiceResponse<string>>> Login(UserLoginDto dto)
        {
            var response = await _authService.Login(dto);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        [HttpPost("client/register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserRequest request)
        {
            var result = await _authService.RegisterAsync(request);
            return Ok(result);
        }

        [HttpGet("user/{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var user = await _authService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }
        [HttpGet("clients")]
        public async Task<IActionResult> GetAllClients()
        {
            var clients = await _authService.GetAllClientsAsync();
            return Ok(clients);
        }

        // PUT /api/users/{id}
        [HttpPut("user/{id}")]
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserRequest request)
        {
            var updated = await _authService.UpdateUserAsync(id, request);
            return Ok(updated);
        }

        [HttpPut("user/{id}/password/reset")]
        public async Task<IActionResult> ResetPassword(Guid id, [FromBody] ResetPasswordRequest request)
        {
            var result = await _authService.ResetPasswordAsync(id, request);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}