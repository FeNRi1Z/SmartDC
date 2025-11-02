using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Repositories.User
{
   public class UserRepository : IUserRepository
   {
      private readonly DataContext _context;

      public UserRepository(DataContext context)
      {
         _context = context;
      }

      public async Task<Users?> GetByEmailAsync(string email)
      {
         return await _context.Users.FirstOrDefaultAsync(u => u.email == email && u.role == UserRole.admin);
      }

      public async Task<Users> AddUserAsync(Users user)
      {
         try
         {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
         }
         catch (Exception ex)
         {
            throw new Exception("Database error while adding user: " + ex.Message, ex);
         }
      }
   }
}