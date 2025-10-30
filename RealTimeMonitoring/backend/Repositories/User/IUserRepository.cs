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
   }
}