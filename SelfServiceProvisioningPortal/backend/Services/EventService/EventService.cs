using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;

namespace backend.Services.EventService
{
    public class EventService:IEventService
    {
        private readonly DataContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly IEmailService _emailService;
        public EventService(DataContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IHubContext<ChatHub> hubContext, IEmailService emailService)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _hubContext = hubContext;
            _emailService = emailService;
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
        public async Task<ServiceResponse<List<GetSelfServiceEventDto>>> GetAllEventsOfUser(string sortBy, string sortOrder)
        {
            var res = new ServiceResponse<List<GetSelfServiceEventDto>>();
            var userId = GetUserId();
            var query = _context.SelfServiceEvents
                .Include(se => se.rack_)
                    .ThenInclude(r => r.user_)
                .Include(se => se.from_package_)
                    .ThenInclude(p => p.service_type_)
                .Include(se => se.to_package_)
                    .ThenInclude(p => p.service_type_)
                .Where(se => se.rack_!.user_!.id == userId);
            if (string.IsNullOrEmpty(sortBy))
            {
                sortBy = "timestamp";
            }
            if (string.IsNullOrEmpty(sortOrder))
            {
                sortOrder = "descending";
            }
            if (sortBy == "timestamp" && sortOrder == "ascending")
            {
               query = query.OrderBy(se => se.timestamp);
            }
            else if (sortBy == "timestamp" && sortOrder == "descending")
            {
                query = query.OrderByDescending(se => se.timestamp);
            }
            else
            {
                query = query.OrderByDescending(se => se.timestamp);
                
            }
            var dbEvents = await query.ToListAsync();
            res.Data = dbEvents.Select(e => _mapper.Map<GetSelfServiceEventDto>(e)).ToList();
            return res;

        }
        public async Task MarkEventAsRead(Guid eventId)
        {
            var ssEvent = await _context.SelfServiceEvents.FindAsync(eventId);
            if (ssEvent != null)
            {
                ssEvent.is_read = true;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<ServiceResponse<List<GetSelfServiceEventDto>>> GetAllEvents()
        {
            var res = new ServiceResponse<List<GetSelfServiceEventDto>>();
            var dbEvents = await _context.SelfServiceEvents
                .Include(se => se.rack_)
                    .ThenInclude(r => r.user_)
                .Include(se => se.rack_)
                    .ThenInclude(r => r.room_)
                .Include(se => se.from_package_)
                    .ThenInclude(p => p.service_type_)
                .Include(se => se.to_package_)
                    .ThenInclude(p => p.service_type_)
                .OrderByDescending(se => se.timestamp)
                .ToListAsync();
            res.Data = dbEvents.Select(e => _mapper.Map<GetSelfServiceEventDto>(e)).ToList();
            return res;
        }
        public async Task<ServiceResponse<List<GetSelfServiceEventDto>>> ApproveEvent(Guid eventId,bool isApproved)
        {
            var res = new ServiceResponse<List<GetSelfServiceEventDto>>();
            var ssEvent = await _context.SelfServiceEvents
                .Include(se => se.rack_)
                    .ThenInclude(r => r.user_)
                .Include(se => se.from_package_)
                    .ThenInclude(p => p.service_type_)
                .Include(se => se.to_package_)
                    .ThenInclude(p => p.service_type_)
                .FirstOrDefaultAsync(se => se.id == eventId);
            if( ssEvent == null)
            {
                res.Success = false;
                res.Message = "Event not found.";
                return res;
            }
            else
            {
                if(isApproved)
                {
                ssEvent.status = EventStatus.InProgress;
                ssEvent.timestamp = DateTime.Now;
                await _context.SaveChangesAsync();
                await _hubContext.Clients.All.SendAsync("StatusUpdated");
                var dbEvents = await _context.SelfServiceEvents
                    .Include(se => se.rack_)
                        .ThenInclude(r => r.user_)
                    .Include(se => se.from_package_)
                        .ThenInclude(p => p.service_type_)
                    .Include(se => se.to_package_)
                        .ThenInclude(p => p.service_type_)
                    .OrderByDescending(se => se.timestamp)
                    .ToListAsync();
                res.Data = dbEvents.Select(e => _mapper.Map<GetSelfServiceEventDto>(e)).ToList();
                return res;
                }
                else
                {
                    ssEvent.status = EventStatus.NotApproved;
                    ssEvent.timestamp = DateTime.Now;
                    await _context.SaveChangesAsync();
                    await _hubContext.Clients.All.SendAsync("StatusUpdated");
                    await _hubContext.Clients.All.SendAsync("RackUpdated");
                    var emailNotification = await _context.ClientEmails.FirstOrDefaultAsync(ce => ce.user_!.id == ssEvent.rack_!.user_!.id && ce.is_selected == true);
                    var subject = $"Unfortunately, your request to change package at rack {ssEvent.rack_!.rack_name} has not been approved";
                    var bodyfornewChange = $"Dear {ssEvent.rack_!.user_!.email},\n\n" +
                        $"Your request to change your {ssEvent.to_package_!.service_type_!.type_name} package at rack {ssEvent.rack_!.rack_name} has been received.\n\n" +
                        $"But with some conditions, your request has not been approved.\n" +
                        $" Please contact the administrator for more information or you can change another package instead.\n\n";
                    if (emailNotification != null)
                    {
                        await _emailService.SendEmailAsync(new SendEmailRequest(emailNotification.email, subject, bodyfornewChange));
                    }
                    var dbEvents = await _context.SelfServiceEvents
                    .Include(se => se.rack_)
                        .ThenInclude(r => r.user_)
                    .Include(se => se.from_package_)
                        .ThenInclude(p => p.service_type_)
                    .Include(se => se.to_package_)
                        .ThenInclude(p => p.service_type_)
                    .OrderByDescending(se => se.timestamp)
                    .ToListAsync();
                    res.Data = dbEvents.Select(e => _mapper.Map<GetSelfServiceEventDto>(e)).ToList();
                    return res;
                }
            }
        }
    }
}