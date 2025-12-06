using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Repositories.Report
{
    public interface IReportRepository
    {
        Task<List<ReportTemplate>> GetAllAsync();
        Task<ReportTemplate?> GetByIdAsync(Guid id);
        Task<ReportTemplate> CreateAsync(ReportTemplate template);
        Task<ReportTemplate?> UpdateAsync(ReportTemplate template);
        Task<bool> SoftDeleteAsync(Guid id);
    }

    public class ReportRepository : IReportRepository
    {
        private readonly DataContext _context;

        public ReportRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<List<ReportTemplate>> GetAllAsync()
        {
            return await _context.ReportTemplate
                .Where(r => r.deleted_at == null)
                .OrderBy(r => r.created_at)
                .ToListAsync();
        }

        public async Task<ReportTemplate?> GetByIdAsync(Guid id)
        {
            return await _context.ReportTemplate
                .FirstOrDefaultAsync(r => r.id == id && r.deleted_at == null);
        }

        public async Task<ReportTemplate> CreateAsync(ReportTemplate template)
        {
            await _context.ReportTemplate.AddAsync(template);
            await _context.SaveChangesAsync();
            return template;
        }

        public async Task<ReportTemplate?> UpdateAsync(ReportTemplate template)
        {
            _context.ReportTemplate.Update(template);
            await _context.SaveChangesAsync();
            return template;
        }

        public async Task<bool> SoftDeleteAsync(Guid id)
        {
            var existing = await _context.ReportTemplate
                .FirstOrDefaultAsync(r => r.id == id && r.deleted_at == null);

            if (existing == null)
                return false;

            existing.deleted_at = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
