using backend.Models;
using backend.Repositories;

namespace backend.Services.Report
{
    public interface IReportService
    {
        Task<List<ReportTemplate>> GetAllAsync();
        Task<ReportTemplate?> GetByIdAsync(Guid id);
        Task<ReportTemplateDto> CreateAsync(CreateReportTemplateDto dto);
        Task<ReportTemplate?> UpdateAsync(Guid id, UpdateReportTemplateDto dto);
        Task<bool> DeleteAsync(Guid id);
    }

    public class ReportService : IReportService
    {
        private readonly IReportRepository _repo;

        public ReportService(IReportRepository repo)
        {
            _repo = repo;
        }

        public Task<List<ReportTemplate>> GetAllAsync()
        {
            return _repo.GetAllAsync();
        }

        public async Task<ReportTemplate?> GetByIdAsync(Guid id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<ReportTemplateDto> CreateAsync(CreateReportTemplateDto dto)
        {
            var entity = new ReportTemplate
            {
                report_name = string.IsNullOrWhiteSpace(dto.report_name)
                    ? "Untitled Report"
                    : dto.report_name.Trim(),
                layout_json = dto.layout_json
            };

            var created = await _repo.CreateAsync(entity);
            return MapToDto(created);
        }

        public async Task<ReportTemplate?> UpdateAsync(Guid id, UpdateReportTemplateDto dto)
        {
            var template = await _repo.GetByIdAsync(id);
            if (template == null) return null;

            if (!string.IsNullOrWhiteSpace(dto.report_name))
                template.report_name = dto.report_name;

            if (dto.layout_json != null)
                template.layout_json = dto.layout_json;

            template.updated_at = DateTime.Now;

            return await _repo.UpdateAsync(template);
        }

        public Task<bool> DeleteAsync(Guid id)
        {
            return _repo.SoftDeleteAsync(id);
        }

        /* ========== Helpers ========== */
        private static ReportTemplateDto MapToDto(ReportTemplate entity)
        {
            return new ReportTemplateDto
            {
                id = entity.id,
                report_name = entity.report_name,
                layout_json = entity.layout_json,
                created_at = entity.created_at,
                updated_at = entity.updated_at
            };
        }
    }
}
