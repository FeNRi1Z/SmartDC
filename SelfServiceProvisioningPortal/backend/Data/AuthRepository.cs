using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Data
{
    public class AuthRepository : IAuthRepository
    {
        private readonly DataContext _context;
        private readonly IConfiguration _configuration;
        public AuthRepository(DataContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
        public async Task<ServiceResponse<int>> Register(Users user, string password)
        {
            var response = new ServiceResponse<int>();
            if (await UserExists(user.email))
            {
                response.Success = false;
                response.Message = "User already exits.";
                return response;
            }
            CreatePasswordHash(password, out byte[] password_hash, out byte[] password_salt);
            user.password_hash = password_hash;
            user.password_salt = password_salt;
            user.created_at = DateTime.UtcNow;
            user.updated_at = DateTime.UtcNow;
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            response.Data = user.id.GetHashCode();
            return response;
        }
        public async Task<bool> UserExists(string email)
        {
            var IsUserExists = await _context.Users.AnyAsync(u => u.email.ToLower() == email.ToLower());
            if (IsUserExists)
            {
                return true;
            }
            return false;

        }
        private void CreatePasswordHash(string password, out byte[] password_hash, out byte[] password_salt)
        {
            using (var hmac = new System.Security.Cryptography.HMACSHA512())
            {
                password_salt = hmac.Key;
                password_hash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            }
        }
    }
}