using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.RackService
{
    public interface IRackService
    {
        Task<ServiceResponse<List<RackEventStatusDto>>> GetRacksByType(string type);
        Task<ServiceResponse<List<GetServicePackageDto>>> GetAllServicePackages();
        Task<ServiceResponse<GetRackPackageDto>> GetPackageByRackName(string rackName, string serviceType);
        Task<ServiceResponse<GetSelfServiceEventDto>> ChangePackage(string rackName, string newPackageName, string serviceType);
    }
}