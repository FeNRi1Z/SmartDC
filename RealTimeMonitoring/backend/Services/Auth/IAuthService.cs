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

      // Client
      Task<RegisterUserResponse> RegisterAsync(RegisterUserRequest request);
      Task<Users?> GetUserByIdAsync(Guid id);
      Task<List<GetClientsDto>> GetAllClientsAsync();
      Task<Users> UpdateUserAsync(Guid id, UpdateUserRequest request);

      Task<ServiceResponse<bool>> ResetPasswordAsync(Guid userId, ResetPasswordRequest request);
   }
}