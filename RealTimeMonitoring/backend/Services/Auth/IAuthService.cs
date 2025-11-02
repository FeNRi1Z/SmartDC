using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.Auth
{
   public interface IAuthService
   {
      Task<ServiceResponse<Guid>> Register(UserRegisterDto dto);
      Task<ServiceResponse<LoginResponseDto>> Login(UserLoginDto dto);
   }
}