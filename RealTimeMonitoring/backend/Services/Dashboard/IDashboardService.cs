using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.Dashboard
{
    public interface IDashboardService
    {
        Task<DashboardOverviewDto> GetOverviewAsync(DateTime? from = null, DateTime? to = null);
    }
}