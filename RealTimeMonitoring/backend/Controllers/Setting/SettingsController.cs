using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers.Setting
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // ถ้ามี auth
    public class SettingsController : ControllerBase
    {
        private readonly ISettingsService _settingsService;

        public SettingsController(ISettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        private Guid GetUserId()
        {
            var idString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.Parse(idString!);
        }

        // ---------- Auto Report Settings ----------
        [HttpGet("auto-report/options")]
        public async Task<ActionResult<ServiceResponse<SettingsOptionsDto>>> GetAutoReportOptions()
        {
            var result = await _settingsService.GetAutoReportOptionsAsync();
            return Ok(result);
        }

        [HttpGet("auto-report")]
        public async Task<ActionResult<ServiceResponse<AutoReportSettingsDto>>> GetAutoReportSettings([FromQuery] Guid reportId, [FromQuery] int schedule)
        {
            var result = await _settingsService.GetAutoReportSettingsAsync(reportId, schedule);
            return Ok(result);
        }

        [HttpPost("auto-report")]
        public async Task<ActionResult<ServiceResponse<bool>>> SaveAutoReportSetting(SaveAutoReportSettingDto request)
        {
            var result = await _settingsService.SaveAutoReportSettingAsync(request);
            return Ok(result);
        }


        // ---------- Fetching Interval Settings ----------
        [HttpGet("fetching-interval")]
        public async Task<ActionResult<ServiceResponse<FetchingIntervalDto>>> GetFetchingInterval()
        {
            var result = await _settingsService.GetFetchingIntervalAsync();
            return Ok(result);
        }

        [HttpPut("fetching-interval")]
        public async Task<ActionResult<ServiceResponse<FetchingIntervalDto>>> UpdateFetchingInterval(UpdateFetchingIntervalDto request)
        {
            var userId = GetUserId();
            var result = await _settingsService.UpdateFetchingIntervalAsync(request, userId);
            return Ok(result);
        }
    }
}