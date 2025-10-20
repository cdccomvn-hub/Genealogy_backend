using GiaPha.Api.Data;
using GiaPha.Api.Dtos.Unions;
using GiaPha.Api.Models.Unions;
using GiaPha.Api.Models.Persons;
using Microsoft.EntityFrameworkCore;

namespace GiaPha.Api.Services.Unions
{
    public class UnionService : IUnionService
    {
        private readonly AppDbContext _db;
        public UnionService(AppDbContext db) => _db = db;

        private static UnionDto Map(Union e) => new(
            e.UnionId, e.TenantId, e.Partner1Id, e.Partner2Id,
            e.UnionType.ToString(), e.StartDate, e.EndDate, e.Notes, e.CreatedAt
        );

        private static UnionType ParseUnionType(string? s)
            => Enum.TryParse<UnionType>(s, true, out var t) ? t : UnionType.marriage;

        private async Task ValidatePartnersAsync(long tenantId, long p1, long p2)
        {
            if (p1 == p2) throw new InvalidOperationException("Partners must be different.");
            var persons = await _db.Persons
                .Where(x => x.PersonId == p1 || x.PersonId == p2)
                .Select(x => new { x.PersonId, x.TenantId })
                .ToListAsync();

            if (persons.Count != 2) throw new InvalidOperationException("Partner not found.");
            if (persons.Any(x => x.TenantId != tenantId))
                throw new InvalidOperationException("Partners must belong to the same tenant.");
        }

        public async Task<UnionDto> CreateAsync(UnionCreateDto dto)
        {
            await ValidatePartnersAsync(dto.tenantId, dto.partner1Id, dto.partner2Id);

            var entity = new Union
            {
                TenantId = dto.tenantId,
                Partner1Id = dto.partner1Id,
                Partner2Id = dto.partner2Id,
                UnionType = ParseUnionType(dto.unionType),
                StartDate = dto.startDate,
                EndDate = dto.endDate,
                Notes = dto.notes
            };

            _db.Unions.Add(entity);
            await _db.SaveChangesAsync();
            return Map(entity);
        }

        public async Task<UnionDto?> GetByIdAsync(long id)
        {
            var e = await _db.Unions.AsNoTracking().FirstOrDefaultAsync(x => x.UnionId == id);
            return e is null ? null : Map(e);
        }

        public async Task<IReadOnlyList<UnionDto>> GetAllAsync(long tenantId, int page = 1, int pageSize = 50, long? personId = null)
        {
            var q = _db.Unions.AsNoTracking().Where(x => x.TenantId == tenantId);
            if (personId.HasValue)
                q = q.Where(x => x.Partner1Id == personId.Value || x.Partner2Id == personId.Value);

            var list = await q.OrderByDescending(x => x.UnionId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return list.Select(Map).ToList();
        }

        public async Task<UnionDto?> UpdateAsync(long id, UnionUpdateDto dto)
        {
            var e = await _db.Unions.FirstOrDefaultAsync(x => x.UnionId == id);
            if (e is null) return null;

            // nếu đổi partner, validate
            long newP1 = dto.partner1Id ?? e.Partner1Id;
            long newP2 = dto.partner2Id ?? e.Partner2Id;
            if (newP1 != e.Partner1Id || newP2 != e.Partner2Id)
                await ValidatePartnersAsync(e.TenantId, newP1, newP2);

            e.Partner1Id = newP1;
            e.Partner2Id = newP2;
            if (dto.unionType != null) e.UnionType = ParseUnionType(dto.unionType);
            e.StartDate = dto.startDate ?? e.StartDate;
            e.EndDate   = dto.endDate   ?? e.EndDate;
            e.Notes     = dto.notes ?? e.Notes;

            await _db.SaveChangesAsync();
            return Map(e);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var e = await _db.Unions.FirstOrDefaultAsync(x => x.UnionId == id);
            if (e is null) return false;
            _db.Unions.Remove(e);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
