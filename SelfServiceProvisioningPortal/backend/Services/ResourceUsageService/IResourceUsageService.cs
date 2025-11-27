using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.ResourceUsageService
{
    public interface IResourceUsageService
    {
        Task<ServiceResponse<List<RackResourceUsageDto>>> GetResourceUsageByType(string resourceType, DateTimeOffset? startDate, DateTimeOffset? endDate);
        Task<ServiceResponse<GetAverageResourceDto>> GetAverageResourceValue();
    }
}