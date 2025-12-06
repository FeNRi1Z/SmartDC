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
        private readonly ILogger<PackageService> _logger;
        public PackageService(DataContext context, IMapper mapper, ILogger<PackageService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<ServiceResponse<AllServicePackageDto>> GetAllServicePackages()
        {
            var res = new ServiceResponse<AllServicePackageDto>();
            var dbBandwidthPackages = await _context.ServicePackages
                .Include(sp => sp.service_type_)
                .Where(sp => sp.service_type_.type_name == "Bandwidth" && sp.deleted_at == null)
                .OrderBy(sp => sp.price)
                .ToListAsync();
            var dbCurrentDrawCapPackages = await _context.ServicePackages
                .Include(sp => sp.service_type_)
                .Where(sp => sp.service_type_.type_name == "Colocation" && sp.deleted_at == null)
                .OrderBy(sp => sp.price)
                .ToListAsync();
            var dbServiceTypes = await _context.ServiceTypes.ToListAsync();
            var allPackage = new AllServicePackageDto
            {
                bandwidth_package = dbBandwidthPackages
                    .Select(sp => _mapper.Map<GetServicePackageDto>(sp)).ToList(),
                current_draw_cap_package = dbCurrentDrawCapPackages
                    .Select(sp => _mapper.Map<GetServicePackageDto>(sp)).ToList(),
                service_types = dbServiceTypes
                    .Select(st => _mapper.Map<GetServiceTypeDto>(st)).ToList()
            };
            res.Data = allPackage;
            return res;
        }
        public async Task<ServiceResponse<List<GetServicePackageDto>>> AddPackage(AddServicePackageDto newPackage)
        {
            var res = new ServiceResponse<List<GetServicePackageDto>>();
            var dbPackage = await _context.ServicePackages.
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
            if (dbPackage == null)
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
            var dbPackage = await _context.ServicePackages
                                          .FirstOrDefaultAsync(p => p.id == packageId && p.deleted_at == null);

            if (dbPackage == null)
            {
                res.Success = false;
                res.Message = "Package not found.";
                res.Data = false;
                return res;
            }

            dbPackage.deleted_at = DateTime.Now;
            await _context.SaveChangesAsync();

            res.Data = true;
            res.Message = "Package soft deleted successfully.";
            return res;
        }


    }
}