using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace backend.Services.RackService
{
    public class RackService : IRackService
    {
        private readonly DataContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public RackService(DataContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        private Guid GetUserId()
        {
            var userIdclaim = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (Guid.TryParse(userIdclaim, out Guid userId))
            {
                return userId;
            }
            throw new UnauthorizedAccessException("User is not authorized");
        }
        public async Task<ServiceResponse<List<GetRackPackageDto>>> GetColocationRacks()
        {
            var res = new ServiceResponse<List<GetRackPackageDto>>();
            var userId = GetUserId();
            var dbRackPackages = await _context.RackPackages
                .Where(rp => rp.rack_!.user_!.id == userId)
                .Where(rp => rp.packages_!.service_type_!.type_name == "Colocation")
                .Include(rp => rp.rack_) // 1. โหลด Racks
                    .ThenInclude(r => r.user_) // 2. โหลด Users ที่อยู่ใน Racks
                .Include(rp => rp.rack_) // 3. โหลด Racks (อีกครั้ง)
                    .ThenInclude(r => r.room_) // 4. โหลด Rooms ที่อยู่ใน Racks
                .Include(rp => rp.packages_)
                    .ThenInclude(p => p.service_type_)
                .ToListAsync();
            //var dbRacks = await _context.Racks.Where(r => r.user_.id == userId).Include(d => d.room_).Include(d => d.user_).ToListAsync();
            res.Data = dbRackPackages.Select(rp => _mapper.Map<GetRackPackageDto>(rp)).ToList();
            return res;
        }

        public async Task<ServiceResponse<List<GetRackPackageDto>>> GetBandwidthRacks()
        {
            var res = new ServiceResponse<List<GetRackPackageDto>>();
            var userId = GetUserId();
            var dbRackPackages = await _context.RackPackages
                .Where(rp => rp.rack_!.user_!.id == userId)
                .Where(rp => rp.packages_!.service_type_!.type_name == "Bandwidth")
                .Include(rp => rp.rack_) // 1. โหลด Racks
                    .ThenInclude(r => r.user_) // 2. โหลด Users ที่อยู่ใน Racks
                .Include(rp => rp.rack_) // 3. โหลด Racks (อีกครั้ง)
                    .ThenInclude(r => r.room_) // 4. โหลด Rooms ที่อยู่ใน Racks
                .Include(rp => rp.packages_)
                    .ThenInclude(p => p.service_type_)
                .ToListAsync();
            //var dbRacks = await _context.Racks.Where(r => r.user_.id == userId).Include(d => d.room_).Include(d => d.user_).ToListAsync();
            res.Data = dbRackPackages.Select(rp => _mapper.Map<GetRackPackageDto>(rp)).ToList();
            return res;
        }
    }
}