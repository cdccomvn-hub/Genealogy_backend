using GiaPha.Api.Data;
using GiaPha.Api.Dtos.Places;
using GiaPha.Api.Models.Places;
using Microsoft.EntityFrameworkCore;

namespace GiaPha.Api.Services.Places
{
    public class PlaceService : IPlaceService
    {
        private readonly AppDbContext _db;
        public PlaceService(AppDbContext db) => _db = db;

        private static PlaceDto Map(Place e) => new(
            e.PlaceId, e.TenantId, e.Name, e.Type.ToString(),
            e.ParentId, e.Lat, e.Lng, e.CreatedAt
        );

        private static PlaceType ParseType(string? s)
            => Enum.TryParse<PlaceType>(s, true, out var t) ? t : PlaceType.other;

        private async Task ValidateHierarchyAsync(long? tenantId, long? parentId)
        {
            if (parentId.HasValue)
            {
                var p = await _db.Places
                    .Where(x => x.PlaceId == parentId.Value)
                    .Select(x => new { x.PlaceId, x.TenantId })
                    .FirstOrDefaultAsync();

                if (p is null) throw new InvalidOperationException($"Parent place not found: {parentId}");

                // Quy tắc: nếu tenantId = null (global), có thể đặt parent global hoặc parent cùng tenant.
                // Nếu tenantId != null, parent phải (null) hoặc cùng tenantId.
                if (tenantId.HasValue && p.TenantId.HasValue && p.TenantId.Value != tenantId.Value)
                    throw new InvalidOperationException("Parent place belongs to a different tenant.");
            }
        }

        public async Task<PlaceDto> CreateAsync(PlaceCreateDto dto)
        {
            await ValidateHierarchyAsync(dto.tenantId, dto.parentId);

            var entity = new Place
            {
                TenantId = dto.tenantId,
                Name = dto.name.Trim(),
                Type = ParseType(dto.type),
                ParentId = dto.parentId,
                Lat = dto.lat,
                Lng = dto.lng
            };

            _db.Places.Add(entity);
            await _db.SaveChangesAsync();
            return Map(entity);
        }

        public async Task<PlaceDto?> GetByIdAsync(long id)
        {
            var e = await _db.Places.AsNoTracking().FirstOrDefaultAsync(x => x.PlaceId == id);
            return e is null ? null : Map(e);
        }

        public async Task<IReadOnlyList<PlaceDto>> GetAllAsync(long? tenantId, int page = 1, int pageSize = 100, long? parentId = null, string? q = null)
        {
            // Lọc: nếu tenantId null -> chỉ trả global; nếu tenantId có giá trị -> trả global + cùng tenant
            var query = _db.Places.AsNoTracking().AsQueryable();

            if (tenantId.HasValue)
                query = query.Where(x => x.TenantId == tenantId || x.TenantId == null);
            else
                query = query.Where(x => x.TenantId == null);

            if (parentId.HasValue) query = query.Where(x => x.ParentId == parentId.Value);

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(x => x.Name.Contains(q));
            }

            var items = await query
                .OrderBy(x => x.Type).ThenBy(x => x.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return items.Select(Map).ToList();
        }

        public async Task<PlaceDto?> UpdateAsync(long id, PlaceUpdateDto dto)
        {
            var e = await _db.Places.FirstOrDefaultAsync(x => x.PlaceId == id);
            if (e is null) return null;

            long? newParent = dto.parentId ?? e.ParentId;

            // validate thay đổi cấp bậc (tenantId giữ nguyên)
            if (newParent != e.ParentId)
                await ValidateHierarchyAsync(e.TenantId, newParent);

            if (!string.IsNullOrWhiteSpace(dto.name)) e.Name = dto.name.Trim();
            if (dto.type != null) e.Type = ParseType(dto.type);
            e.ParentId = newParent;
            e.Lat = dto.lat;
            e.Lng = dto.lng;

            await _db.SaveChangesAsync();
            return Map(e);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            // Không cho xóa nếu còn con
            var hasChildren = await _db.Places.AnyAsync(x => x.ParentId == id);
            if (hasChildren) throw new InvalidOperationException("Cannot delete a place that has child places.");

            var e = await _db.Places.FirstOrDefaultAsync(x => x.PlaceId == id);
            if (e is null) return false;
            _db.Places.Remove(e);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
