using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.Setting
{
    public class SettingsService : ISettingsService
    {
        private readonly DataContext _context;

        public SettingsService(DataContext context)
        {
            _context = context;
        }

        public async Task<ServiceResponse<SettingsOptionsDto>> GetAutoReportOptionsAsync()
        {
            var res = new ServiceResponse<SettingsOptionsDto>();

            var reports = await _context.ReportTemplate
                .Where(r => r.deleted_at == null)
                .OrderBy(r => r.report_name)
                .Select(r => new SimpleReportTemplateDto
                {
                    Id = r.id,
                    ReportName = r.report_name
                })
                .ToListAsync();

            var admins = await _context.Users
                .Where(u => u.role == UserRole.admin)
                .OrderBy(u => u.first_name)
                .Select(u => new SimpleUserDto
                {
                    Id = u.id,
                    DisplayName = $"{u.first_name} {u.last_name}".Trim()
                })
                .ToListAsync();

            res.Data = new SettingsOptionsDto
            {
                Reports = reports,
                AdminReceivers = admins
            };

            return res;
        }

        public async Task<ServiceResponse<AutoReportSettingsDto>> GetAutoReportSettingsAsync(Guid reportId, int schedule)
        {
            var res = new ServiceResponse<AutoReportSettingsDto>();

            var schedules = await _context.ReportSchedules
                .Include(rs => rs.report_)
                .Include(rs => rs.user_)
                .Where(rs =>
                    rs.report_ != null &&
                    rs.report_.id == reportId &&
                    rs.schedule == schedule
                )
                .ToListAsync();

            if (!schedules.Any())
            {
                // ✅ ถือว่าปกติ ยังไม่เคยตั้งค่า
                res.Data = null;
                return res;
            }

            var first = schedules.First();

            res.Data = new AutoReportSettingsDto
            {
                ReportTemplateId = first.report_!.id,
                ReportName = first.report_!.report_name,
                Schedule = first.schedule,
                ReceiverIds = schedules
                    .Where(rs => rs.user_ != null)
                    .Select(rs => rs.user_!.id)
                    .Distinct()
                    .ToList()
            };

            return res;
        }

        public async Task<ServiceResponse<bool>> SaveAutoReportSettingAsync(SaveAutoReportSettingDto request)
        {
            var res = new ServiceResponse<bool>();

            // ✅ ตรวจ report มีจริง
            var report = await _context.ReportTemplate
                .FirstOrDefaultAsync(r => r.id == request.report_id && r.deleted_at == null);

            if (report == null)
            {
                res.Success = false;
                res.Message = "Report not found";
                return res;
            }

            // ✅ ลบเฉพาะ config เดิมของ report + schedule นี้
            var oldSchedules = await _context.ReportSchedules
                .Include(x => x.report_)
                .Where(x =>
                    x.report_!.id == request.report_id &&
                    x.schedule == request.schedule
                )
                .ToListAsync();

            _context.ReportSchedules.RemoveRange(oldSchedules);

            // ✅ ถ้า receiver_ids = null หรือ ว่าง → แปลว่า "ไม่ต้องมีผู้รับ"
            if (request.receiver_ids == null || !request.receiver_ids.Any())
            {
                await _context.SaveChangesAsync();

                res.Data = true;
                res.Message = "Auto report cleared (no receivers)";
                return res;
            }

            // ✅ เพิ่มใหม่เฉพาะ receiver ที่เลือก
            foreach (var userId in request.receiver_ids.Distinct())
            {
                var user = await _context.Users.FindAsync(userId);

                if (user == null || user.role != UserRole.admin)
                    continue;

                var schedule = new ReportSchedules
                {
                    report_ = report,
                    user_ = user,
                    schedule = request.schedule
                };

                _context.ReportSchedules.Add(schedule);
            }

            await _context.SaveChangesAsync();

            res.Data = true;
            res.Message = "Auto report updated";
            return res;
        }



        public async Task<ServiceResponse<FetchingIntervalDto>> GetFetchingIntervalAsync()
        {
            var res = new ServiceResponse<FetchingIntervalDto>();

            var interval = await _context.FetchingInterval
                .Include(x => x.updated_by_)
                .FirstOrDefaultAsync();

            if (interval == null)
            {
                res.Data = new FetchingIntervalDto
                {
                    interval = 5
                };
                return res;
            }

            res.Data = new FetchingIntervalDto
            {
                id = interval.id,
                interval = interval.interval,
                updated_by = interval.updated_by_?.username,
                updated_at = interval.updated_at
            };

            return res;
        }

        public async Task<ServiceResponse<FetchingIntervalDto>> UpdateFetchingIntervalAsync(UpdateFetchingIntervalDto request, Guid userId)
        {
            var res = new ServiceResponse<FetchingIntervalDto>();

            var interval = await _context.FetchingInterval
                .Include(x => x.updated_by_)
                .FirstOrDefaultAsync();

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                res.Success = false;
                res.Message = "User not found";
                return res;
            }

            if (interval == null)
            {
                interval = new FetchingInterval
                {
                    interval = request.interval,
                    updated_by_ = user,
                    created_at = DateTime.Now,
                    updated_at = DateTime.Now
                };

                _context.FetchingInterval.Add(interval);
            }
            else
            {
                interval.interval = request.interval;
                interval.updated_by_ = user;
                interval.updated_at = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            res.Data = new FetchingIntervalDto
            {
                id = interval.id,
                interval = interval.interval,
                updated_by = interval.updated_by_?.username,
                updated_at = interval.updated_at
            };

            return res;
        }
    }
}