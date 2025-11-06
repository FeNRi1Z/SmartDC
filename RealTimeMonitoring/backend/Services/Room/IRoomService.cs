using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.Room
{
    public interface IRoomService
    {
        Task<ServiceResponse<List<LookupDto>>> GetRoomsAsync();
    }
}