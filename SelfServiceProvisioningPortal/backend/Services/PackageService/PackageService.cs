using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.PackageService
{
    public class PackageService : IPackageService
    {
        private readonly DataContext _context;
        private readonly IMapper _mapper;
        public PackageService(DataContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<ServiceResponse<List<GetServicePackageDto>>> GetAllServicePackages()
        {
            var res = new ServiceResponse<List<GetServicePackageDto>>();
            var dbPackages = await _context.ServicePackages
                .Include(sp => sp.service_type_)
                .ToListAsync();
            res.Data = dbPackages.Select(p => _mapper.Map<GetServicePackageDto>(p)).ToList();
            return res;
        }
        public async Task<ServiceResponse<List<GetServicePackageDto>>> AddPackage(AddServicePackageDto newPackage)
        {
            var res = new ServiceResponse<List<GetServicePackageDto>>();
            var dbPackage = _context.ServicePackages.
                Include(sp => sp.service_type_).FirstOrDefaultAsync(sp => sp.package_name == newPackage.package_name);
            if (dbPackage != null)
            {
                res.Success = false;
                res.Message = "Package with the same name already exists.";
                return res;
            }
            else
            {
                var package = _mapper.Map<ServicePackages>(newPackage);
                _context.ServicePackages.Add(package);
                await _context.SaveChangesAsync();
                res.Data = await _context.ServicePackages
                    .Include(sp => sp.service_type_)
                    .Select(sp => _mapper.Map<GetServicePackageDto>(sp)).ToListAsync();
                return res;
            }
            
        }
        public async Task<ServiceResponse<GetServicePackageDto>> EditPackage(EditServicePackageDto updatePackage)
        {
            var res = new ServiceResponse<GetServicePackageDto>();
            var dbPackage = await _context.ServicePackages
                .Include(sp => sp.service_type_)
                .FirstOrDefaultAsync(sp => sp.id == updatePackage.id);
            if ( dbPackage == null)
            {
                res.Success = false;
                res.Message = "Package not found.";
                return res;
            }
            else
            {
                dbPackage.package_name = updatePackage.package_name;
                dbPackage.package_details = updatePackage.package_details;
                dbPackage.value = updatePackage.value;
                dbPackage.price = updatePackage.price;
                await _context.SaveChangesAsync();
                res.Data = _mapper.Map<GetServicePackageDto>(dbPackage);
                return res;
            }
        }
        public async Task<ServiceResponse<bool>> DeletePackage(Guid packageId)
        {
            var res = new ServiceResponse<bool>();
            var dbPackage = await _context.ServicePackages.FindAsync(packageId);
            if (dbPackage == null)
            {
                res.Success = false;
                res.Message = "Package not found.";
                res.Data = false;
                return res;
            }
            else
            {
                _context.ServicePackages.Remove(dbPackage);
                await _context.SaveChangesAsync();
                res.Data = true;
                return res;
            }
        }
        
    }
}