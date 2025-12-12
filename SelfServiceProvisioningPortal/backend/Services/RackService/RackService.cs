using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace backend.Services.RackService
{
    public class RackService : IRackService
    {
        private readonly DataContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IEmailService _emailService;
        private readonly IHubContext<ChatHub> _hubContext;
        public RackService(DataContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IEmailService emailService, IHubContext<ChatHub> hubContext)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _emailService = emailService;
            _hubContext = hubContext;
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

        public async Task<ServiceResponse<List<RackAllServiceDto>>> GetAllRacksForUser()
        {
            var res = new ServiceResponse<List<RackAllServiceDto>>();
            var userId = GetUserId();
            var dbRack = await _context.Racks
                .Where(rp => rp.user_!.id == userId && rp.deleted_at == null)
                .Select(g => new RackAllServiceDto
                {
                    id = g.id,
                    rack_name = g.rack_name,
                    room_name = g.room_!.room_name,
                    package_bandwidth_ = _context.RackPackages
                                    .Include(rp => rp.packages_)
                                        .ThenInclude(p => p.service_type_)
                                    .Include(rp => rp.rack_)
                                        .ThenInclude(r => r.user_)
                                    .Where(rp => rp.rack_id == g.id &&
                                                 rp.packages_!.service_type_!.type_name == "Bandwidth")
                                    .Select(rp => _mapper.Map<GetRackPackageDto>(rp))
                                    .FirstOrDefault(),
                    package_colocation_ = _context.RackPackages
                                    .Include(rp => rp.packages_)
                                        .ThenInclude(p => p.service_type_)
                                    .Include(rp => rp.rack_)
                                        .ThenInclude(r => r.user_)
                                    .Where(rp => rp.rack_id == g.id &&
                                                 rp.packages_!.service_type_!.type_name == "Colocation")
                                    .Select(rp => _mapper.Map<GetRackPackageDto>(rp))
                                    .FirstOrDefault()
                }).ToListAsync();
            res.Data = dbRack;
            return res;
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
            var query =
                from rack in _context.Racks
                            .Include(r => r.user_)
                            .Include(r => r.room_)
                            .Where(r => r.user_!.id == userId && r.deleted_at == null)
                join rp in _context.RackPackages
                    .Include(rp => rp.packages_)
                        .ThenInclude(p => p.service_type_)
                    .Where(rp => rp.packages_!.service_type_!.type_name == type)
                on rack.id equals rp.rack_id into rpJoin
                from rp in rpJoin.DefaultIfEmpty()
                join le in LastEventQuery on rack.id equals le.rack_id into leJoin
                from le in leJoin.DefaultIfEmpty()
                join se in _context.SelfServiceEvents
                    .Include(se => se.from_package_)
                        .ThenInclude(p => p.service_type_)
                    .Include(se => se.to_package_)
                        .ThenInclude(p => p.service_type_)
                on new { K1 = rack.id, K2 = le.LastestTimeStamp }
                equals new { K1 = se.rack_id, K2 = se.timestamp } into seJoin
                from se in seJoin.DefaultIfEmpty()
                select new { rack, rp, se };
            var dbRackEvent = await query.Select(x => new RackEventStatusDto
            {
                rack_package_ = new GetRackPackageDto
                {
                    rack_ = _mapper.Map<GetRackDto>(x.rack),
                    packages_ = x.rp != null ? _mapper.Map<GetServicePackageDto>(x.rp.packages_) : null
                },
                self_service_event_ = x.se != null ? _mapper.Map<GetSelfServiceEventDto>(x.se) : null
            }).ToListAsync();
            //var dbRacks = await _context.Racks.Where(r => r.user_.id == userId).Include(d => d.room_).Include(d => d.user_).ToListAsync();
            res.Data = dbRackEvent;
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
                .Where(rp => rp.rack_.rack_name == rackName && rp.rack_.user_!.id == userId && rp.rack_.deleted_at == null && rp.packages_!.service_type_!.type_name == serviceType)
                .OrderBy(rp => rp.packages_!.package_name)
                .FirstOrDefaultAsync();
            res.Data = _mapper.Map<GetRackPackageDto>(dbPackages); ;
            return res;
        }
        public async Task<ServiceResponse<GetSelfServiceEventDto>> ChangePackage(string rackName, string newPackageName, string serviceType)
        {
            var res = new ServiceResponse<GetSelfServiceEventDto>();
            var userId = GetUserId();
            var emailNotification = await _context.ClientEmails.
                Where(ce => ce.user_.id == userId && ce.is_selected == true)
                .FirstOrDefaultAsync();
            var dbRackPackage = await _context.RackPackages
                .Include(rp => rp.rack_)
                    .ThenInclude(r => r.user_)
                .Include(rp => rp.packages_)
                    .ThenInclude(p => p.service_type_)
                .Where(rp => rp.rack_.rack_name == rackName && rp.rack_.user_!.id == userId && rp.packages_!.service_type_!.type_name == serviceType)
                .FirstOrDefaultAsync();
            var dbRack = await _context.Racks
                .Include(r => r.user_)
                .Include(r => r.room_)
                .Where(r => r.rack_name == rackName && r.user_!.id == userId)
                .FirstOrDefaultAsync();
            if (dbRack == null)
            {
                res.Success = false;
                res.Message = "Rack not found or does not belong to this user.";
                return res;
            }
            var dbNewPackage = await _context.ServicePackages
            .Include(sp => sp.service_type_)
            .Where(sp => sp.package_name == newPackageName)
                .FirstOrDefaultAsync();
            if (dbNewPackage == null)
            {
                res.Success = false;
                res.Message = "New Package not  found";
                return res;
            }
            var newEvent = new SelfServiceEvents
            {
                rack_id = dbRack.id,
                rack_ = dbRack,
                from_package_ = dbRackPackage?.packages_,
                to_package_ = dbNewPackage,
                status = EventStatus.Pending
            };
            _context.SelfServiceEvents.Add(newEvent);
            await _context.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("NewEvents", _mapper.Map<GetSelfServiceEventDto>(newEvent));
            if (dbRackPackage == null)
            {
                var newRackPackage = new RackPackages
                {
                    rack_id = dbRack.id,
                    packages_id = dbNewPackage.id
                };
                _context.RackPackages.Add(newRackPackage);
                await _context.SaveChangesAsync();
                var subjectfornewChange = $"You have changed your {serviceType} package";
                var bodyfornewChange = $"Dear {dbRack.user_!.email},\n\n" +
                        $"Your request to change your {serviceType} package at rack {rackName} has been received.\n\n" +
                        $"Details of your request:\n" +
                        $"You are asking to change package  to {newEvent.to_package_!.package_name} with value {newEvent.to_package_!.value} {newEvent.to_package_!.service_type_!.unit}.\n\n" +
                        $"Now the status of your request is {newEvent.status}." +
                        $" Please wait for admin to approve your request and we will proceed to change your package at your rack later.\n\n";
                if (emailNotification != null)
                {
                    await _emailService.SendEmailAsync(new SendEmailRequest(emailNotification.email, subjectfornewChange, bodyfornewChange));
                    res.Data = _mapper.Map<GetSelfServiceEventDto>(newEvent);
                    return res;
                }
                else
                {
                    res.Success = false;
                    res.Message = "You have not selected email for noitification. Please select email in Manage Alert section.";
                    return res;
                }
            }
            else
            {
                dbRackPackage.packages_ = dbNewPackage;
                await _context.SaveChangesAsync();
                var subject = $"You have changed your {serviceType} package";
                var body = $"Dear {dbRackPackage.rack_.user_!.email},\n\n" +
                            $"Your request to change your {serviceType} package at rack {rackName} has been received.\n\n" +
                            $"Details of your request:\n" +
                            $"You are asking to change package from {newEvent.from_package_!.package_name} with value {newEvent.from_package_!.value} {newEvent.from_package_!.service_type_!.unit}" +
                            $" to {newEvent.to_package_!.package_name} with value {newEvent.to_package_!.value} {newEvent.to_package_!.service_type_!.unit}.\n\n" +
                            $"Now the status of your request is {newEvent.status}." +
                            $" Please wait for admin to approve your request and we will proceed to change your package at your rack later.\n\n";
                if (emailNotification != null)
                {
                    await _emailService.SendEmailAsync(new SendEmailRequest(emailNotification.email, subject, body));
                    res.Data = _mapper.Map<GetSelfServiceEventDto>(newEvent);
                    return res;
                }
                else
                {
                    res.Success = false;
                    res.Message = "You have not selected email for noitification. Please select email in Manage Alert section.";
                    return res;
                }
            }


        }
        public async Task<ServiceResponse<GetSelfServiceEventDto>> CancelChangePackage(string rackName, string serviceType)
        {
            var res = new ServiceResponse<GetSelfServiceEventDto>();
            var userId = GetUserId();
            var clientEmail = await _context.ClientEmails.
                                    FirstOrDefaultAsync(c => c.user_.id == userId && c.is_selected == true);
            var dbEvent = await _context.SelfServiceEvents
                .Include(se => se.rack_)
                    .ThenInclude(r => r.user_)
                .Include(se => se.from_package_)
                    .ThenInclude(p => p.service_type_)
                .Include(se => se.to_package_)
                    .ThenInclude(p => p.service_type_)
                .Where(se => se.rack_.rack_name == rackName && se.rack_.user_!.id == userId
                    && se.to_package_!.service_type_!.type_name == serviceType && se.status == EventStatus.Pending)
                .OrderByDescending(se => se.timestamp)
                .FirstOrDefaultAsync();
            if (dbEvent == null)
            {
                res.Success = false;
                res.Message = "No pending event found for this rack and service type.";
                return res;
            }
            else
            {
                dbEvent.status = EventStatus.Canceled;
                dbEvent.timestamp = DateTime.Now;
                await _context.SaveChangesAsync();
                var dbRackPackage = await _context.RackPackages
                                        .FirstOrDefaultAsync(rp => rp.rack_id == dbEvent.rack_.id && rp.packages_id == dbEvent.to_package_.id);
                if (dbRackPackage != null)
                {

                    if (dbEvent.from_package_ != null)
                    {
                        dbRackPackage.packages_id = dbEvent.from_package_.id;
                    }
                    else
                    {
                        _context.RackPackages.Remove(dbRackPackage);
                    }
                    await _context.SaveChangesAsync();
                    if (clientEmail != null)
                    {
                        var subject = $"Success, your request to cancel change package at rack {dbEvent.rack_.rack_name} was success";
                        var body = $"Dear {dbEvent.rack_.user_!.email},\n\n" +
                                    $"Your request to change your {dbEvent.to_package_.service_type_.type_name} package at rack {dbEvent.rack_.rack_name} has been canceled.\n\n" +
                                    $"Now you can continue using your previous package or select a new package to change.\n\n";
                        await _emailService.SendEmailAsync(new SendEmailRequest(clientEmail.email, subject, body));
                        await _hubContext.Clients.All.SendAsync("StatusUpdated");
                        await _hubContext.Clients.All.SendAsync("RackUpdated");
                    }
                }
                res.Data = _mapper.Map<GetSelfServiceEventDto>(dbEvent); ;
                return res;
            }

        }
        public async Task<ServiceResponse<float>> GetCurrentBill()
        {
            var res = new ServiceResponse<float>();
            var userId = GetUserId();
            var currentBill = await _context.RackPackages
                .Include(rp => rp.rack_)
                    .ThenInclude(r => r.user_)
                .Include(rp => rp.packages_)
                .Where(rp => rp.rack_.user_!.id == userId)
                .SumAsync(rp => rp.packages_!.price);
            res.Data = currentBill;
            return res;
        }
        public async Task<ServiceResponse<List<RackAllServiceDto>>> GetAllRacks()
        {
            var res = new ServiceResponse<List<RackAllServiceDto>>();
            var dbRack = await _context.Racks
                .Where(rp => rp.deleted_at == null)
                .OrderByDescending(r => r.updated_at)
                .Select(g => new RackAllServiceDto
                {
                    id = g.id,
                    rack_name = g.rack_name,
                    room_id = g.room_!.id,
                    room_name = g.room_!.room_name,
                    floor = g.room_!.floor,
                    client_id = g.user_!.id,
                    client_name = g.user_!.first_name + " " + g.user_!.last_name,
                    package_bandwidth_ = _context.RackPackages
                                    .Include(rp => rp.packages_)
                                        .ThenInclude(p => p.service_type_)
                                    .Include(rp => rp.rack_)
                                        .ThenInclude(r => r.user_)
                                    .Where(rp => rp.rack_id == g.id &&
                                                 rp.packages_!.service_type_!.type_name == "Bandwidth")
                                    .Select(rp => _mapper.Map<GetRackPackageDto>(rp))
                                    .FirstOrDefault(),
                    package_colocation_ = _context.RackPackages
                                    .Include(rp => rp.packages_)
                                        .ThenInclude(p => p.service_type_)
                                    .Include(rp => rp.rack_)
                                        .ThenInclude(r => r.user_)
                                    .Where(rp => rp.rack_id == g.id &&
                                                 rp.packages_!.service_type_!.type_name == "Colocation")
                                    .Select(rp => _mapper.Map<GetRackPackageDto>(rp))
                                    .FirstOrDefault()
                }).ToListAsync();
            res.Data = dbRack;
            return res;
        }
        public async Task<ServiceResponse<List<GetRoomDto>>> GetAllRooms()
        {
            var res = new ServiceResponse<List<GetRoomDto>>();
            var dbRooms = await _context.Rooms.ToListAsync();
            res.Data = dbRooms.Select(r => _mapper.Map<GetRoomDto>(r)).ToList();
            return res;
        }
        public async Task<ServiceResponse<List<GetRackPackageDto>>> AddRack(AddRackDto newRack)
        {
            var res = new ServiceResponse<List<GetRackPackageDto>>();
            var dbRack = await _context.Racks
                .Include(r => r.user_)
                .FirstOrDefaultAsync(r => r.rack_name == newRack.rack_name);
            if (dbRack != null)
            {
                res.Success = false;
                res.Message = "Rack with the same name already exists.";
                return res;
            }
            else
            {
                var rack = _mapper.Map<Racks>(newRack);
                _context.Racks.Add(rack);
                await _context.SaveChangesAsync();
                var dbRacks = await _context.Racks
                        .Include(r => r.room_)
                        .Include(r => r.user_)
                        .FirstOrDefaultAsync(r => r.rack_name == newRack.rack_name);
                if (dbRacks != null)
                {
                    if (newRack.bandwidth_package_id.HasValue)
                    {
                        var rackPackageBandwidth = new RackPackages
                        {
                            rack_id = dbRacks.id,
                            packages_id = newRack.bandwidth_package_id.Value
                        };
                        _context.RackPackages.Add(rackPackageBandwidth);
                    }

                    if (newRack.current_draw_cap_id.HasValue)
                    {
                        var rackPackageColocation = new RackPackages
                        {
                            rack_id = dbRacks.id,
                            packages_id = newRack.current_draw_cap_id.Value
                        };
                        _context.RackPackages.Add(rackPackageColocation);
                    }

                    await _context.SaveChangesAsync();
                }
                res.Data = await _context.RackPackages
                        .Include(rp => rp.rack_)
                            .ThenInclude(r => r.user_)
                        .Include(rp => rp.packages_)
                            .ThenInclude(p => p.service_type_)
                        .Select(rp => _mapper.Map<GetRackPackageDto>(rp))
                        .ToListAsync();
                return res;
            }
        }
        public async Task<ServiceResponse<GetRackDto>> EditRack(EditRackDto updateRack)
        {
            var res = new ServiceResponse<GetRackDto>();
            var dbRack = await _context.Racks
                .Include(r => r.user_)
                .FirstOrDefaultAsync(r => r.id == updateRack.id);
            if (dbRack == null)
            {
                res.Success = false;
                res.Message = "Rack not found.";
                return res;
            }
            else
            {
                dbRack.rack_name = updateRack.rack_name;
                dbRack.user_id = updateRack.user_id;
                dbRack.room_id = updateRack.room_id;
                await _context.SaveChangesAsync();
                res.Data = _mapper.Map<GetRackDto>(dbRack);
                return res;
            }
        }
        public async Task<ServiceResponse<bool>> DeleteRack(Guid rackId)
        {
            var res = new ServiceResponse<bool>();
            var dbRack = await _context.Racks.FindAsync(rackId);
            if (dbRack == null)
            {
                res.Success = false;
                res.Message = "Rack not found.";
                res.Data = false;
                return res;
            }
            else
            {
                dbRack.deleted_at = DateTime.Now;
                await _context.SaveChangesAsync();
                res.Data = true;
                res.Message = "Rack soft deleted successfully.";
                return res;
            }
        }
    }
}