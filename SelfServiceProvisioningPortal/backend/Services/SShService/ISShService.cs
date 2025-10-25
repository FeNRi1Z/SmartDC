using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.SShService
{
    public interface ISShService
    {
        Task<ServiceResponse<string>> ExecuteSShCommand(string host, string username, string password, string description, string interfaceName);
    }
}