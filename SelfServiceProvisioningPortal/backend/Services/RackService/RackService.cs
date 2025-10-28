using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.RackService
{
    public class RackService:IRackService
    {
        private readonly DataContext _context;
        private readonly IMapper _mapper;
        public RackService(DataContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<ServiceResponse<List<GetRackDto>>> GetAllRacks()
        {
            var res = new ServiceResponse<List<GetRackDto>>();
            var dbRacks = await _context.Racks.Include(d => d.room_).ToListAsync();
            res.Data = dbRacks.Select(r => _mapper.Map<GetRackDto>(r)).ToList();
            return res;
        }
    }
}