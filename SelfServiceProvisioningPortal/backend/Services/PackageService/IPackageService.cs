using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.PackageService
{
    public interface IPackageService
    {
        Task<ServiceResponse<AllServicePackageDto>> GetAllServicePackages();
        Task<ServiceResponse<List<GetServicePackageDto>>> AddPackage(AddServicePackageDto newPackage);
        Task<ServiceResponse<GetServicePackageDto>> EditPackage(EditServicePackageDto updatePackage);
        Task<ServiceResponse<bool>> DeletePackage(Guid packageId);
    }
}