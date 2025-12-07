using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;

namespace backend.Services.Auth
{
   public class AuthService : IAuthService
   {
      private readonly IUserRepository _userRepo;
      private readonly IMapper _mapper;
      private readonly IConfiguration _configuration;

      public AuthService(IUserRepository userRepo, IMapper mapper, IConfiguration configuration)
      {
         _userRepo = userRepo;
         _mapper = mapper;
         _configuration = configuration;

      }
      public async Task<ServiceResponse<Guid>> Register(UserRegisterDto dto)
      {
         var response = new ServiceResponse<Guid>();

         if (await _userRepo.GetByEmailAsync(dto.email) != null)
         {
            response.Success = false;
            response.Message = "Email already exists";
            return response;
         }
         // var newUser = _mapper.Map<Users>(dto);
         var newUser = new Users();
         newUser.email = dto.email;
         newUser.username = dto.username;

         CreatePasswordHash(dto.password, out byte[] passwordHash, out byte[] passwordSalt);
         newUser.password_hash = passwordHash;
         newUser.password_salt = passwordSalt;

         try
         {
            var createdUser = await _userRepo.AddUserAsync(newUser);

            response.Data = createdUser.id;
            response.Message = "User registered successfully";
         }
         catch (Exception ex)
         {
            response.Success = false;
            response.Message = ex.Message;
         }

         return response;
      }
      public async Task<ServiceResponse<LoginResponseDto>> Login(UserLoginDto dto)
      {
         var response = new ServiceResponse<LoginResponseDto>();
         var user = await _userRepo.GetByEmailAsync(dto.email);

         if (user == null)
         {
            response.Success = false;
            response.Message = "Invalid email!";
            return response;
         }

         if (!VerifyPasswordHash(dto.password, user.password_hash, user.password_salt))
         {
            response.Success = false;
            response.Message = "Invalid password!";
            return response;
         }

         var token = CreateToken(user);

         response.Data = new LoginResponseDto
         {
            token = token,
            id = user.id,
            username = user.username
         };
         response.Message = "User login successfully";
         return response;
      }

      public async Task<RegisterUserResponse> RegisterAsync(RegisterUserRequest request)
      {
         // Check duplicate email
         var existsEmail = await _userRepo.GetByEmailAsync(request.email);
         if (existsEmail != null)
            throw new Exception("Email already registered.");

         // Check duplicate username
         var existsUser = await _userRepo.GetByUsernameAsync(request.username);
         if (existsUser != null)
            throw new Exception("Username already taken.");

         // Generate password hash + salt
         CreatePasswordHash(request.password, out byte[] hash, out byte[] salt);

         // Create user object
         var newUser = new Users
         {
            first_name = request.first_name,
            last_name = request.last_name,
            email = request.email,
            username = request.username,
            password_hash = hash,
            password_salt = salt,
            address = request.address,
            post_code = request.post_code,
            phone = request.phone,
            role = UserRole.client
         };

         // Save to database
         var saved = await _userRepo.CreateAsync(newUser);

         return new RegisterUserResponse
         {
            id = saved.id,
            username = saved.username,
            email = saved.email
         };
      }

      public async Task<Users?> GetUserByIdAsync(Guid id)
      {
         return await _userRepo.GetByIdAsync(id);
      }

      public async Task<List<GetClientsDto>> GetAllClientsAsync()
      {
         return await _userRepo.GetAllByRoleAsync(UserRole.client);
      }

      public async Task<Users> UpdateUserAsync(Guid id, UpdateUserRequest req)
      {
         var user = await _userRepo.GetByIdAsync(id);

         if (user == null)
            throw new Exception("User not found");

         user.first_name = req.first_name;
         user.last_name = req.last_name;
         user.username = req.username;
         user.email = req.email;

         user.address = req.address;
         user.post_code = req.post_code;
         user.phone = req.phone;

         return await _userRepo.UpdateAsync(user);
      }

      private void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
      {
         using (var hmac = new System.Security.Cryptography.HMACSHA512())
         {
            passwordSalt = hmac.Key;
            passwordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
         }
      }

      private bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
      {
         using (var hmac = new System.Security.Cryptography.HMACSHA512(passwordSalt))
         {
            var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            return computedHash.SequenceEqual(passwordHash);
         }
      }

      private string CreateToken(Users user)
      {
         var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.id.ToString()),
                new Claim(ClaimTypes.Name, user.username)
            };

         var appSettingsToken = _configuration.GetSection("AppSettings:Token").Value;
         if (appSettingsToken is null)
         {
            throw new Exception("AppSettings Token is null!");
         }

         SymmetricSecurityKey key = new SymmetricSecurityKey(System.Text.Encoding.UTF8
                .GetBytes(appSettingsToken));

         SigningCredentials creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

         var tokenDescriptor = new SecurityTokenDescriptor
         {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.Now.AddDays(30),
            SigningCredentials = creds
         };

         JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
         SecurityToken token = tokenHandler.CreateToken(tokenDescriptor);

         return tokenHandler.WriteToken(token);
      }

      public async Task<ServiceResponse<bool>> ResetPasswordAsync(Guid userId, ResetPasswordRequest request)
      {
         var response = new ServiceResponse<bool>();

         var user = await _userRepo.GetByIdAsync(userId);
         if (user == null)
         {
            response.Success = false;
            response.Message = "User not found";
            return response;
         }

         CreatePasswordHash(request.NewPassword, out byte[] newHash, out byte[] newSalt);
         user.password_hash = newHash;
         user.password_salt = newSalt;

         await _userRepo.UpdateAsync(user);

         response.Data = true;
         response.Message = "Password reset successfully";
         return response;
      }
   }
}