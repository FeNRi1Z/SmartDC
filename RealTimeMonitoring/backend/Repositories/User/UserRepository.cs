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

      public async Task<Users?> GetByUsernameAsync(string username)
      {
         return await _context.Users.FirstOrDefaultAsync(x => x.username == username);
      }

      public async Task<Users> CreateAsync(Users user)
      {
         _context.Users.Add(user);
         await _context.SaveChangesAsync();
         return user;
      }

      public async Task<Users?> GetByIdAsync(Guid id)
      {
         return await _context.Users
             .FirstOrDefaultAsync(u => u.id == id);
      }

      public async Task<List<GetClientsDto>> GetAllByRoleAsync(UserRole role)
      {
         return await _context.Users
             .Where(u => u.role == role)
             .Select(u => new GetClientsDto
             {
                 id = u.id,
                 username = u.username,
                 email = u.email,
                 fullName = u.first_name + " " + u.last_name,
                 address = u.address,
                 phone = u.phone,
                 created_at = u.created_at
             })
             .ToListAsync();
      }

      public async Task<Users> UpdateAsync(Users user)
      {
         _context.Users.Update(user);
         await _context.SaveChangesAsync();
         return user;
      }
   }
}