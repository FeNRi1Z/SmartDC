using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Data
{
    public interface IAuthRepository
    {
        Task<ServiceResponse<int>> Register(Users user, string password);
    }
}