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
            response.Message = "Invalid email or password!";
            return response;
         }

         if (!VerifyPasswordHash(dto.password, user.password_hash, user.password_salt))
         {
            response.Success = false;
            response.Message = "Invalid email or password!";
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
            Expires = DateTime.Now.AddDays(7),
            SigningCredentials = creds
         };

         JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
         SecurityToken token = tokenHandler.CreateToken(tokenDescriptor);

         return tokenHandler.WriteToken(token);
      }
   }
}