using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Repositories.Room
{
    public class RoomRepository : IRoomRepository
    {
        private readonly DataContext _context;
        public RoomRepository(DataContext context)
        {
            _context = context;
        }
        public async Task<Rooms?> GetRoomByIdAsync(Guid id)
        {
            return await _context.Rooms.FindAsync(id);
        }

        public async Task<IEnumerable<LookupDto>> GetRoomsAsync()
        {
            return await _context.Rooms
                   .AsNoTracking()
                   .Select(x => new LookupDto
                   {
                       id = x.id,
                       name = x.room_name,
                       more_data = x.floor
                   })
                   .OrderBy(x => x.name)
                   .ToListAsync();
        }
    }
}