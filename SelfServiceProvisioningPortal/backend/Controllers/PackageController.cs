using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.Services.PackageService;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PackageController : ControllerBase
    {
        private readonly IPackageService _packageService;
        public PackageController(IPackageService packageService)
        {
            _packageService = packageService;
        }
        [HttpGet("GetAllServicePackages")]
        public async Task<ActionResult<ServiceResponse<AllServicePackageDto>>> GetAllServicePackages()
        {
            return Ok(await _packageService.GetAllServicePackages());
        }
        [HttpPost("AddPackage")]
        public async Task<ActionResult<ServiceResponse<List<GetServicePackageDto>>>> AddPackage([FromBody] AddServicePackageDto newPackage)
        {
            return Ok(await _packageService.AddPackage(newPackage));
        }
        [HttpPut("EditPackage")]
        public async Task<ActionResult<ServiceResponse<GetServicePackageDto>>> EditPackage([FromBody] EditServicePackageDto updatePackage)
        {
            return Ok(await _packageService.EditPackage(updatePackage));
        }
        [HttpDelete("DeletePackage/{packageId}")]
        public async Task<ActionResult<ServiceResponse<bool>>> DeletePackage([FromRoute] Guid packageId)
        {
            return Ok(await _packageService.DeletePackage(packageId));
        }
    }
}