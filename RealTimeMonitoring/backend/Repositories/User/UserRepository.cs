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

      public Task<Users?> GetByUsernameAsync(string username)
      {
         return _context.Users.FirstOrDefaultAsync(x => x.username == username);
      }

      public async Task<Users> CreateAsync(Users user)
      {
         _context.Users.Add(user);
         await _context.SaveChangesAsync();
         return user;
      }

      public Task<Users?> GetByIdAsync(Guid id)
      {
         return _context.Users
             .AsNoTracking()
             .Where(u => u.id == id)
             .Select(u => new Users
             {
                id = u.id,
                first_name = u.first_name,
                last_name = u.last_name,
                username = u.username,
                email = u.email,
                address = u.address,
                post_code = u.post_code,
                phone = u.phone,
             })
             .FirstOrDefaultAsync();
      }

      public async Task<Users> UpdateAsync(Users user)
      {
         _context.Users.Update(user);
         await _context.SaveChangesAsync();
         return user;
      }
   }
}