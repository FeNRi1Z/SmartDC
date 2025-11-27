using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.PackageService
{
    public interface IPackageService
    {
        Task<ServiceResponse<List<GetServicePackageDto>>> GetAllServicePackages();
        Task<ServiceResponse<List<GetServicePackageDto>>> AddPackage(AddServicePackageDto newPackage);
        Task<ServiceResponse<GetServicePackageDto>> EditPackage(EditServicePackageDto updatePackage);
    }
}