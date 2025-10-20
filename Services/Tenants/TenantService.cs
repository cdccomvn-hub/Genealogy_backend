using GiaPha.Api.Data;
using GiaPha.Api.Dtos.Tenants;
using GiaPha.Api.Models.Tenants;
using Microsoft.EntityFrameworkCore;

namespace GiaPha.Api.Services.Tenants
{
    public class TenantService : ITenantService
    {
        private readonly AppDbContext _db;
        public TenantService(AppDbContext db) => _db = db;

        public async Task<TenantDto> CreateAsync(TenantCreateDto dto)
        {
            // chống trùng slug (nếu có)
            if (!string.IsNullOrWhiteSpace(dto.Slug))
            {
                var existed = await _db.Tenants.AnyAsync(x => x.Slug == dto.Slug);
                if (existed) throw new InvalidOperationException("Slug already exists.");
            }

            var entity = new Tenant
            {
                Name = dto.Name.Trim(),
                Slug = string.IsNullOrWhiteSpace(dto.Slug) ? null : dto.Slug.Trim()
            };

            _db.Tenants.Add(entity);
            await _db.SaveChangesAsync();

            return new TenantDto(entity.TenantId, entity.Name, entity.Slug, entity.CreatedAt);
        }

        public async Task<TenantDto?> GetByIdAsync(long id)
        {
            var e = await _db.Tenants.AsNoTracking().FirstOrDefaultAsync(x => x.TenantId == id);
            return e is null ? null : new TenantDto(e.TenantId, e.Name, e.Slug, e.CreatedAt);
        }

        public async Task<IReadOnlyList<TenantDto>> GetAllAsync(int page = 1, int pageSize = 50, string? q = null)
        {
            var query = _db.Tenants.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(x => x.Name.Contains(q) || (x.Slug != null && x.Slug.Contains(q)));
            }

            var items = await query
                .OrderByDescending(x => x.TenantId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new TenantDto(e.TenantId, e.Name, e.Slug, e.CreatedAt))
                .ToListAsync();

            return items;
        }

        public async Task<TenantDto?> UpdateAsync(long id, TenantUpdateDto dto)
        {
            var e = await _db.Tenants.FirstOrDefaultAsync(x => x.TenantId == id);
            if (e is null) return null;

            if (!string.IsNullOrWhiteSpace(dto.Slug))
            {
                var existed = await _db.Tenants.AnyAsync(x => x.Slug == dto.Slug && x.TenantId != id);
                if (existed) throw new InvalidOperationException("Slug already exists.");
            }

            e.Name = dto.Name.Trim();
            e.Slug = string.IsNullOrWhiteSpace(dto.Slug) ? null : dto.Slug.Trim();
            await _db.SaveChangesAsync();

            return new TenantDto(e.TenantId, e.Name, e.Slug, e.CreatedAt);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var e = await _db.Tenants.FirstOrDefaultAsync(x => x.TenantId == id);
            if (e is null) return false;

            _db.Tenants.Remove(e);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
