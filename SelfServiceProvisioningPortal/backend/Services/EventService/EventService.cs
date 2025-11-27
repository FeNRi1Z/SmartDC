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
        public EventService(DataContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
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