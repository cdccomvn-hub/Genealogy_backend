using GiaPha.Api.Data;
using GiaPha.Api.Dtos.Relations;
using GiaPha.Api.Models.Persons;
using GiaPha.Api.Models.Unions;
using GiaPha.Api.Models.Relations;
using Microsoft.EntityFrameworkCore;

namespace GiaPha.Api.Services.Relations
{
    public class ParentChildService : IParentChildService
    {
        private readonly AppDbContext _db;
        public ParentChildService(AppDbContext db) => _db = db;

        private static ParentChildDto Map(ParentChild e) => new(
            e.LinkId, e.TenantId, e.ParentId, e.ChildId, e.RelationshipType.ToString(),
            e.UnionId, e.Notes, e.CreatedAt
        );

        private static ParentChildType ParseType(string? s)
            => Enum.TryParse<ParentChildType>(s, true, out var t) ? t : ParentChildType.biological;

        private async Task ValidateAsync(long tenantId, long parentId, long childId, long? unionId)
        {
            if (parentId == childId) throw new InvalidOperationException("Parent and child must be different.");

            var persons = await _db.Persons
                .Where(x => x.PersonId == parentId || x.PersonId == childId)
                .Select(x => new { x.PersonId, x.TenantId })
                .ToListAsync();

            if (!persons.Any(x => x.PersonId == parentId))
                throw new InvalidOperationException($"Parent not found: {parentId}");
            if (!persons.Any(x => x.PersonId == childId))
                throw new InvalidOperationException($"Child not found: {childId}");
            if (persons.Any(x => x.TenantId != tenantId))
                throw new InvalidOperationException("Parent and child must belong to the same tenant.");

            if (unionId.HasValue)
            {
                var u = await _db.Unions
                    .Where(x => x.UnionId == unionId.Value)
                    .Select(x => new { x.UnionId, x.TenantId, x.Partner1Id, x.Partner2Id })
                    .FirstOrDefaultAsync();

                if (u is null) throw new InvalidOperationException($"Union not found: {unionId}");
                if (u.TenantId != tenantId) throw new InvalidOperationException("Union tenant mismatch.");

                // tuỳ chọn: bắt buộc parent phải là 1 trong 2 partner của union
                if (u.Partner1Id != parentId && u.Partner2Id != parentId)
                    throw new InvalidOperationException("Parent must be a partner of the specified union.");
            }
        }

        public async Task<ParentChildDto> CreateAsync(ParentChildCreateDto dto)
        {
            await ValidateAsync(dto.tenantId, dto.parentId, dto.childId, dto.unionId);

            var entity = new ParentChild
            {
                TenantId = dto.tenantId,
                ParentId = dto.parentId,
                ChildId = dto.childId,
                RelationshipType = ParseType(dto.relationshipType),
                UnionId = dto.unionId,
                Notes = dto.notes
            };
            _db.ParentChilds.Add(entity);
            await _db.SaveChangesAsync();
            return Map(entity);
        }

        public async Task<ParentChildDto?> GetByIdAsync(long id)
        {
            var e = await _db.ParentChilds.AsNoTracking().FirstOrDefaultAsync(x => x.LinkId == id);
            return e is null ? null : Map(e);
        }

        public async Task<IReadOnlyList<ParentChildDto>> GetAllAsync(long tenantId, int page = 1, int pageSize = 100, long? parentId = null, long? childId = null)
        {
            var q = _db.ParentChilds.AsNoTracking().Where(x => x.TenantId == tenantId);
            if (parentId.HasValue) q = q.Where(x => x.ParentId == parentId.Value);
            if (childId.HasValue)  q = q.Where(x => x.ChildId  == childId.Value);

            var list = await q.OrderByDescending(x => x.LinkId)
                              .Skip((page - 1) * pageSize)
                              .Take(pageSize)
                              .ToListAsync();
            return list.Select(Map).ToList();
        }

        public async Task<ParentChildDto?> UpdateAsync(long id, ParentChildUpdateDto dto)
        {
            var e = await _db.ParentChilds.FirstOrDefaultAsync(x => x.LinkId == id);
            if (e is null) return null;

            long newParent = dto.parentId ?? e.ParentId;
            long newChild  = dto.childId  ?? e.ChildId;
            long? newUnion = dto.unionId;

            // nếu có thay đổi liên quan, validate lại
            if (newParent != e.ParentId || newChild != e.ChildId || newUnion != e.UnionId)
                await ValidateAsync(e.TenantId, newParent, newChild, newUnion);

            e.ParentId = newParent;
            e.ChildId  = newChild;
            if (dto.relationshipType != null) e.RelationshipType = ParseType(dto.relationshipType);
            e.UnionId  = newUnion;
            e.Notes    = dto.notes ?? e.Notes;

            await _db.SaveChangesAsync();
            return Map(e);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var e = await _db.ParentChilds.FirstOrDefaultAsync(x => x.LinkId == id);
            if (e is null) return false;
            _db.ParentChilds.Remove(e);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
