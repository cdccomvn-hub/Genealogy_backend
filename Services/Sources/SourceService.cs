using GiaPha.Api.Data;
using GiaPha.Api.Dtos.Sources;
using GiaPha.Api.Models.Sources;
using Microsoft.EntityFrameworkCore;

namespace GiaPha.Api.Services.Sources
{
    public class SourceService : ISourceService
    {
        private readonly AppDbContext _db;
        public SourceService(AppDbContext db) => _db = db;

        private static SourceType ParseType(string? s)
            => Enum.TryParse<SourceType>(s, true, out var t) ? t : SourceType.other;

        private static SourceDto Map(Source e) => new(
            e.SourceId, e.TenantId, e.Title, e.SourceType.ToString(), e.Url, e.Notes, e.CreatedAt
        );

        public async Task<SourceDto> CreateAsync(SourceCreateDto dto)
        {
            // tenant phải tồn tại
            var tenantExists = await _db.Tenants.AsNoTracking().AnyAsync(x => x.TenantId == dto.tenantId);
            if (!tenantExists) throw new InvalidOperationException($"Tenant not found: {dto.tenantId}");

            var entity = new Source
            {
                TenantId = dto.tenantId,
                Title = dto.title.Trim(),
                SourceType = ParseType(dto.sourceType),
                Url = string.IsNullOrWhiteSpace(dto.url) ? null : dto.url.Trim(),
                Notes = dto.notes
            };
            _db.Sources.Add(entity);
            await _db.SaveChangesAsync();
            return Map(entity);
        }

        public async Task<SourceDto?> GetByIdAsync(long id)
        {
            var e = await _db.Sources.AsNoTracking().FirstOrDefaultAsync(x => x.SourceId == id);
            return e is null ? null : Map(e);
        }

        public async Task<IReadOnlyList<SourceDto>> GetAllAsync(long tenantId, int page = 1, int pageSize = 100, string? q = null)
        {
            var query = _db.Sources.AsNoTracking().Where(x => x.TenantId == tenantId);
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(x => x.Title.Contains(q) || (x.Url != null && x.Url.Contains(q)));
            }

            var list = await query.OrderByDescending(x => x.SourceId)
                                  .Skip((page - 1) * pageSize)
                                  .Take(pageSize)
                                  .ToListAsync();
            return list.Select(Map).ToList();
        }

        public async Task<SourceDto?> UpdateAsync(long id, SourceUpdateDto dto)
        {
            var e = await _db.Sources.FirstOrDefaultAsync(x => x.SourceId == id);
            if (e is null) return null;

            if (!string.IsNullOrWhiteSpace(dto.title)) e.Title = dto.title.Trim();
            if (dto.sourceType != null) e.SourceType = ParseType(dto.sourceType);
            e.Url = string.IsNullOrWhiteSpace(dto.url) ? e.Url : dto.url!.Trim();
            e.Notes = dto.notes ?? e.Notes;

            await _db.SaveChangesAsync();
            return Map(e);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var e = await _db.Sources.FirstOrDefaultAsync(x => x.SourceId == id);
            if (e is null) return false;
            _db.Sources.Remove(e); // cascade xoá citations
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
