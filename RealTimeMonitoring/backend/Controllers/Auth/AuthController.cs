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

        [HttpPost("Register")]
        public async Task<ActionResult<ServiceResponse<Guid>>> Register(UserRegisterDto dto)
        {
            var response = await _authService.Register(dto);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }
        
        [HttpPost("Login")]
        public async Task<ActionResult<ServiceResponse<string>>> Login(UserLoginDto dto)
        {
            var response = await _authService.Login(dto);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }
    }
}