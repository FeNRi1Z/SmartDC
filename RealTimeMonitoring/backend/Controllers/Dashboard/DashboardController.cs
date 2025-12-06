using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers.Dashboard
{
    [ApiController]
    [Route("api/dashboard/")]
    [Authorize] // ถ้าไม่อยากล็อกอินก่อนก็เอาออกได้
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("overview")]
        [ProducesResponseType(typeof(DashboardOverviewDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<DashboardOverviewDto>> GetOverview(
            [FromQuery] DateTime? from = null,
            [FromQuery] DateTime? to = null)
        {
            var result = await _dashboardService.GetOverviewAsync(from, to);
            return Ok(result);
        }
    }
}