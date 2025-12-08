using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Dtos.Setting
{
    public class AutoReportSettingsDto
    {
        public Guid ReportTemplateId { get; set; }
        public string? ReportName { get; set; }
        /// <summary>
        /// 1 = Daily, 2 = Weekly, 3 = Monthly
        /// </summary>
        public int Schedule { get; set; }
        public List<Guid> ReceiverIds { get; set; } = new();
    }

    public class SaveAutoReportSettingDto
    {
        public Guid report_id { get; set; }
        public int schedule { get; set; }
        public List<Guid>? receiver_ids { get; set; } = new();
    }

    public class AutoReportSettingDto
    {
        public Guid report_id { get; set; }
        public string report_name { get; set; } = string.Empty;
        public int schedule { get; set; }
        public List<Guid> receivers { get; set; } = new();
    }


    // ใช้สำหรับโหลด option ให้หน้า UI
    public class SettingsOptionsDto
    {
        public List<SimpleReportTemplateDto> Reports { get; set; } = new();
        public List<SimpleUserDto> AdminReceivers { get; set; } = new();
    }

    public class SimpleReportTemplateDto
    {
        public Guid Id { get; set; }
        public string ReportName { get; set; } = string.Empty;
    }

    public class SimpleUserDto
    {
        public Guid Id { get; set; }
        public string DisplayName { get; set; } = string.Empty; // "first last" หรือ email
    }

    // Fetching interval
    public class FetchingIntervalDto
    {
        public Guid id { get; set; }
        public int interval { get; set; }
        public string? updated_by { get; set; }
        public DateTime updated_at { get; set; }
    }

    public class UpdateFetchingIntervalDto
    {
        public int interval { get; set; }
    }
}