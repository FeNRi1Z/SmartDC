using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.RackService
{
    public interface IRackService
    {
        Task<ServiceResponse<List<GetRackPackageDto>>> GetColocationRacks();
        Task<ServiceResponse<List<GetRackPackageDto>>> GetBandwidthRacks();
    }
}