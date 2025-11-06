using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.Room
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _roomRepository;
        public RoomService(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;

        }
        public async Task<ServiceResponse<List<LookupDto>>> GetRoomsAsync()
        {
            var response = new ServiceResponse<List<LookupDto>>();
            response.Data = (await _roomRepository.GetRoomsAsync()).ToList();
            return response;
        }
    }
}