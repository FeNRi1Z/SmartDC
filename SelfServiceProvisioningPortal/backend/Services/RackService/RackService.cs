using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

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
        

        public async Task<ServiceResponse<List<RackEventStatusDto>>> GetRacksByType(string type)
        {
            var res = new ServiceResponse<List<RackEventStatusDto>>();
            var userId = GetUserId();
            var LastEventQuery = _context.SelfServiceEvents
            .Where(g => g.from_package_!.service_type_!.type_name == type || g.to_package_!.service_type_!.type_name == type)
            .GroupBy(e => e.rack_id)
            .Select(g => new
            {
                rack_id = g.Key,
                LastestTimeStamp = g.Max(e => e.timestamp)
            });
            var query = _context.RackPackages
                // .Include(rp => rp.rack_) // 1. โหลด Racks
                //     .ThenInclude(r => r.user_) // 2. โหลด Users ที่อยู่ใน Racks
                // .Include(rp => rp.rack_) // 3. โหลด Racks (อีกครั้ง)
                //     .ThenInclude(r => r.room_) // 4. โหลด Rooms ที่อยู่ใน Racks
                // .Include(rp => rp.packages_)
                //     .ThenInclude(p => p.service_type_)
                .Join(_context.SelfServiceEvents,
                rp => rp.rack_.id,
                se => se.rack_id,
                (rp, se) => new { rp, se })
                .Join(LastEventQuery,
                rs => new { Key1 = rs.se.rack_id, Key2 = rs.se.timestamp },
                let => new { Key1 = let.rack_id, Key2 = let.LastestTimeStamp },
                (rs, let) => new { rs.rp, rs.se })
                .Where(anon => anon.rp.rack_!.user_!.id == userId)
                .Where(anon => anon.rp.packages_!.service_type_!.type_name == type);
            var dbRackEvent = await query.Select(x => new RackEventStatusDto
            {
                rack_package_ = new GetRackPackageDto
                {
                    rack_ = new GetRackDto
                    {
                        rack_name = x.rp.rack_.rack_name,
                        user_ = new GetUserDto
                        {
                            email = x.rp.rack_.user_!.email
                        },
                        room_ = new GetRoomDto
                        {
                            room_name = x.rp.rack_.room_!.room_name,
                            floor = x.rp.rack_.room_!.floor
                        }
                    },
                    packages_ = new GetServicePackageDto
                    {
                        service_type_ = new GetServiceTypeDto
                        {
                            type_name = x.rp.packages_!.service_type_!.type_name,
                            unit = x.rp.packages_!.service_type_!.unit
                        },
                        package_name = x.rp.packages_!.package_name,
                        value = x.rp.packages_!.value,
                        package_details = x.rp.packages_!.package_details,
                        price = x.rp.packages_!.price
                    }
                },
                self_service_event_ = new GetSelfServiceEventDto
                {
                    from_package_ = new GetServicePackageDto
                    {
                        service_type_ = new GetServiceTypeDto
                        {
                            type_name = x.se.from_package_!.service_type_!.type_name,
                            unit = x.se.from_package_!.service_type_!.unit
                        },
                        package_name = x.se.from_package_!.package_name,
                        value = x.se.from_package_!.value
                    },
                    to_package_ = new GetServicePackageDto
                    {
                        service_type_ = new GetServiceTypeDto
                        {
                            type_name = x.se.to_package_!.service_type_!.type_name,
                            unit = x.se.to_package_!.service_type_!.unit
                        },
                        package_name = x.se.to_package_!.package_name,
                        value = x.se.to_package_!.value
                    },
                    status = x.se.status,
                }
            }).ToListAsync();
            //var dbRacks = await _context.Racks.Where(r => r.user_.id == userId).Include(d => d.room_).Include(d => d.user_).ToListAsync();
            res.Data = dbRackEvent;
            return res;
        }
        public async Task<ServiceResponse<List<GetServicePackageDto>>> GetAllServicePackages()
        {
            var res = new ServiceResponse<List<GetServicePackageDto>>();
            var dbPackages = await _context.ServicePackages
                .Include(sp => sp.service_type_)
                .ToListAsync();
            res.Data = dbPackages.Select(p => _mapper.Map<GetServicePackageDto>(p)).ToList();
            return res;
        }
        public async Task<ServiceResponse<GetRackPackageDto>> GetPackageByRackName(string rackName, string serviceType)
        {
            var res = new ServiceResponse<GetRackPackageDto>();
            var userId = GetUserId();
            var dbPackages = await _context.RackPackages
                .Include(rp => rp.rack_)
                    .ThenInclude(r => r.user_)
                .Include(rp => rp.packages_)
                    .ThenInclude(p => p.service_type_)
                .Where(rp => rp.rack_.rack_name == rackName && rp.rack_.user_!.id == userId && rp.packages_!.service_type_!.type_name == serviceType)
                .FirstOrDefaultAsync();
            res.Data = _mapper.Map<GetRackPackageDto>(dbPackages); ;
            return res;
        }
        public async Task<ServiceResponse<GetSelfServiceEventDto>> ChangePackage(string rackName, string newPackageName, string serviceType)
        {
            var res = new ServiceResponse<GetSelfServiceEventDto>();
            var userId = GetUserId();
            var dbRackPackage = await _context.RackPackages
                .Include(rp => rp.rack_)
                    .ThenInclude(r => r.user_)
                .Include(rp => rp.packages_)
                    .ThenInclude(p => p.service_type_)
                .Where(rp => rp.rack_.rack_name == rackName && rp.rack_.user_!.id == userId && rp.packages_!.service_type_!.type_name == serviceType)
                .FirstOrDefaultAsync();
            if(dbRackPackage ==null)
            {
                res.Success = false;
                res.Message = "Rack or Package not found";
            }
            var dbNewPackage = await _context.ServicePackages
            .Include(sp => sp.service_type_)
            .Where(sp => sp.package_name == newPackageName)
                .FirstOrDefaultAsync();
            if(dbNewPackage == null)
            {
                res.Success = false;
                res.Message = "New Package not  found";
            }
            var newEvent = new SelfServiceEvents
            {
                rack_id = dbRackPackage!.rack_!.id,
                from_package_ = dbRackPackage.packages_,
                to_package_ = dbNewPackage,
                status = EventStatus.Pending
            };
            _context.SelfServiceEvents.Add(newEvent);
            await _context.SaveChangesAsync();
            dbRackPackage.packages_ = dbNewPackage;
            await _context.SaveChangesAsync();
            res.Data = _mapper.Map<GetSelfServiceEventDto>(newEvent);
            return res;
        }
    }
}