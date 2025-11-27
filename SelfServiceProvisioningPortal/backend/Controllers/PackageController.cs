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
        public async Task<ActionResult<ServiceResponse<List<GetServicePackageDto>>>> GetAllServicePackages()
        {
            return Ok(await _packageService.GetAllServicePackages());
        }

    }
}