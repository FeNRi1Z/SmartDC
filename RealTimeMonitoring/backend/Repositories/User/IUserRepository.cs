using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Repositories.User
{
   public interface IUserRepository
   {
      Task<Users?> GetByEmailAsync(string email);
      Task<Users> AddUserAsync(Users user);

      // CLient
      Task<Users?> GetByUsernameAsync(string username);
      Task<Users> CreateAsync(Users user);
      Task<Users?> GetByIdAsync(Guid id);
      Task<List<GetClientsDto>> GetAllByRoleAsync(UserRole role);
      Task<Users> UpdateAsync(Users user);
   }
}