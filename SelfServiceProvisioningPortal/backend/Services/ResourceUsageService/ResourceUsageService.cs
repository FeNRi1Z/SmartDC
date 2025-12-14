using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;
namespace backend.Services.ResourceUsageService
{
    public class ResourceUsageService : IResourceUsageService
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
                            ru.service_type_ != null &&
                            ru.service_type_.type_name == resourceType);
            if (startDate.HasValue && endDate.HasValue)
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
            try
            {
                var userId = GetUserId();
                var sevenDaysAgo = DateTimeOffset.UtcNow.AddDays(-7);

                // 1. ดึงข้อมูลทั้งหมดของ User นี้ใน 7 วัน มาเก็บใน List ก่อน (Materialize Query)
                // การทำแบบนี้ลดความเสี่ยง Error ตอนสั่ง .Average() ใน Database
                var usageList = await _context.ResourceUsages
                    .Include(ru => ru.rack_)
                        .ThenInclude(r => r.user_)
                    .Include(ru => ru.service_type_)
                    .Where(ru => ru.rack_ != null &&
                                ru.rack_.user_ != null &&
                                ru.rack_.user_.id == userId &&
                                ru.timestamp >= sevenDaysAgo)
                    .ToListAsync(); // <--- ดึงมาเลย ปลอดภัยกว่า

                // 2. ถ้าไม่มีข้อมูลเลย ให้ Return 0 ทั้งหมด (และ Success = true)
                if (!usageList.Any())
                {
                    res.Data = new GetAverageResourceDto
                    {
                        average_current_draw_cap = 0,
                        current_draw_cap_unit = PackageUnits.KVA, // ใส่ค่า Default
                        average_bandwidth = 0,
                        bandwidth_unit = PackageUnits.Gbps // ใส่ค่า Default
                    };
                    res.Success = true; // <--- สำคัญ! ต้องเป็น true เพื่อไม่ให้ frontend ตกใจ
                    res.Message = "No usage data found (Defaulting to 0).";
                    return res;
                }

                // 3. แยกข้อมูลออกเป็นกลุ่ม (ทำใน Memory เร็วและปลอดภัย)
                var colocationData = usageList.Where(u => u.service_type_?.type_name == "Colocation").ToList();
                var bandwidthData = usageList.Where(u => u.service_type_?.type_name == "Bandwidth").ToList();

                // 4. คำนวณอย่างระมัดระวัง (เช็ค .Any() ก่อนหา .Average() เสมอ)

                // --- Colocation ---
                float avgColo = 0;
                PackageUnits unitColo = PackageUnits.KVA; // Default
                if (colocationData.Any())
                {
                    avgColo = colocationData.Average(u => u.volume);
                    unitColo = colocationData.First().service_type_?.unit ?? PackageUnits.KVA;
                }

                // --- Bandwidth ---
                float avgBandwidth = 0;
                PackageUnits unitBandwidth = PackageUnits.Gbps; // Default
                if (bandwidthData.Any())
                {
                    avgBandwidth = bandwidthData.Average(u => u.volume);
                    unitBandwidth = bandwidthData.First().service_type_?.unit ?? PackageUnits.Gbps;
                }

                // 5. ประกอบร่างส่งกลับ
                res.Data = new GetAverageResourceDto
                {
                    average_current_draw_cap = (float)Math.Round(avgColo, 2),
                    current_draw_cap_unit = unitColo,
                    average_bandwidth = (float)Math.Round(avgBandwidth, 2),
                    bandwidth_unit = unitBandwidth
                };
                res.Success = true;
                return res;
            }
            catch (Exception ex)
            {
                // กันเหนียว ถ้ามีอะไรพลาดจริงๆ ให้ส่ง Error กลับไปแบบ Graceful
                res.Success = false;
                res.Message = "Error calculating average: " + ex.Message;
                return res;
            }
        }
    }
}