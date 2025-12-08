using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.Setting
{
    public interface ISettingsService
    {
        Task<ServiceResponse<SettingsOptionsDto>> GetAutoReportOptionsAsync();
        Task<ServiceResponse<AutoReportSettingsDto>> GetAutoReportSettingsAsync(Guid reportId, int schedule);
        Task<ServiceResponse<bool>> SaveAutoReportSettingAsync(SaveAutoReportSettingDto request);

        Task<ServiceResponse<FetchingIntervalDto>> GetFetchingIntervalAsync();
        Task<ServiceResponse<FetchingIntervalDto>> UpdateFetchingIntervalAsync(UpdateFetchingIntervalDto request, Guid currentUserId);
    }
}