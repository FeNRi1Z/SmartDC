using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;
namespace backend.Services.ResourceUsageService
{
    public class ResourceUsageService :IResourceUsageService
    {
        private readonly DataContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMapper _mapper;
        private readonly ILogger<ResourceUsageService> _logger;
        public ResourceUsageService(DataContext context, IHttpContextAccessor httpContextAccessor, IMapper mapper, ILogger<ResourceUsageService> logger)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _mapper = mapper;
            _logger = logger;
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
        
        public async Task<ServiceResponse<List<RackResourceUsageDto>>> GetResourceUsageByType(string resourceType, DateTimeOffset? startDate, DateTimeOffset? endDate)
        {
            var res = new ServiceResponse<List<RackResourceUsageDto>>();
            var userId = GetUserId();
            var query = _context.ResourceUsages
                .Include(ru => ru.rack_)
                    .ThenInclude(r => r.user_)
                .Include(ru => ru.service_type_)
                .Where(ru => ru.rack_ != null &&
                            ru.rack_.user_ != null &&
                            ru.rack_.user_.id == userId && 
                            ru.service_type_!= null &&
                            ru.service_type_.type_name == resourceType);
            if(startDate.HasValue && endDate.HasValue)
            {
                DateTimeOffset endDateExclusive = endDate.Value.AddDays(1);
                _logger.LogInformation($"Filtering resource usage from {startDate.Value} to {endDateExclusive}");
                query = query.Where(ru => ru.timestamp > startDate.Value && ru.timestamp < endDateExclusive);
            }
            else
            {
                var sevenDaysAgo = DateTimeOffset.UtcNow.AddDays(-7);
                query = query.Where(ru => ru.timestamp >= sevenDaysAgo);
            }
            var dbUsages = await query.GroupBy(ru => ru.rack_!.rack_name)
                .Select(g => new RackResourceUsageDto
                {
                    rack_name = g.Key,
                    resource_usage_ = g.OrderBy(ru_in => ru_in.timestamp)
                        .Select(ru_in => _mapper.Map<GetResourceUsageDto>(ru_in)).ToList()
                }).ToListAsync();
            res.Data = dbUsages;
            return res;
        }
        public async Task<ServiceResponse<GetAverageResourceDto>> GetAverageResourceValue()
        {
            var res = new ServiceResponse<GetAverageResourceDto>();
            var userId = GetUserId();
            var sevenDaysAgo = DateTimeOffset.UtcNow.AddDays(-7);
            var query = _context.ResourceUsages
                .Include(ru => ru.rack_)
                    .ThenInclude(r => r.user_)
                .Include(ru => ru.service_type_)
                .Where(ru => ru.rack_ != null &&
                            ru.rack_.user_ != null &&
                            ru.rack_.user_.id == userId &&
                            ru.timestamp >= sevenDaysAgo);
           float averageCurrentDrawCap = query
                .Where(ru => ru.service_type_ != null && ru.service_type_.type_name == "Colocation")
                .Average(ru => ru.volume);
            float roundCurrentDrawCap = (float)Math.Round(averageCurrentDrawCap, 2);
            var currentDrawCapUnit = await query
                .Where(ru => ru.service_type_ != null && ru.service_type_.type_name == "Colocation")
                .Select(ru => ru.service_type_.unit)
                .FirstOrDefaultAsync();
            float averageBandwidth = query
                .Where(ru => ru.service_type_ != null && ru.service_type_.type_name == "Bandwidth")
                .Average(ru => ru.volume);
            float roundBandwidth = (float)Math.Round(averageBandwidth, 2);
            var bandwidthUnit = await query
                .Where(ru => ru.service_type_ != null && ru.service_type_.type_name == "Bandwidth")
                .Select(ru => ru.service_type_.unit)
                .FirstOrDefaultAsync();  
            var averageResource = new GetAverageResourceDto
            {
                average_current_draw_cap = roundCurrentDrawCap,
                current_draw_cap_unit = currentDrawCapUnit,
                average_bandwidth = roundBandwidth,
                bandwidth_unit = bandwidthUnit 
            };
            res.Data = averageResource;
            return res;
        }
    }
}