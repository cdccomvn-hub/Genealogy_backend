using GiaPha.Api.Data;
using GiaPha.Api.Dtos.Users;
using GiaPha.Api.Models.Users;
using Microsoft.EntityFrameworkCore;

namespace GiaPha.Api.Services.Users
{
    public class MembershipService : IMembershipService
    {
        private readonly AppDbContext _db;
        public MembershipService(AppDbContext db) => _db = db;

        private static TenantRole ParseRole(string? s)
            => Enum.TryParse<TenantRole>(s, true, out var r) ? r : TenantRole.viewer;

        private static MembershipDto Map(UserMembership m)
            => new(m.MembershipId, m.UserId, m.TenantId, m.Role.ToString(), m.CreatedAt);

        public async Task<MembershipDto> CreateAsync(MembershipCreateDto dto)
        {
            var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == dto.userId);
            if (user is null) throw new InvalidOperationException($"User not found: {dto.userId}");

            var tenantExists = await _db.Tenants.AsNoTracking().AnyAsync(x => x.TenantId == dto.tenantId);
            if (!tenantExists) throw new InvalidOperationException($"Tenant not found: {dto.tenantId}");

            var dup = await _db.UserMemberships.AnyAsync(x => x.UserId == dto.userId && x.TenantId == dto.tenantId);
            if (dup) throw new InvalidOperationException("User is already a member of this tenant.");

            var m = new UserMembership
            {
                UserId = dto.userId,
                TenantId = dto.tenantId,
                Role = ParseRole(dto.role)
            };
            _db.UserMemberships.Add(m);
            await _db.SaveChangesAsync();
            return Map(m);
        }

        public async Task<IReadOnlyList<MembershipDto>> GetByUserAsync(long userId)
        {
            var list = await _db.UserMemberships.AsNoTracking()
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.MembershipId)
                .ToListAsync();
            return list.Select(Map).ToList();
        }

        public async Task<IReadOnlyList<MembershipDto>> GetByTenantAsync(long tenantId)
        {
            var list = await _db.UserMemberships.AsNoTracking()
                .Where(x => x.TenantId == tenantId)
                .OrderByDescending(x => x.MembershipId)
                .ToListAsync();
            return list.Select(Map).ToList();
        }

        public async Task<MembershipDto?> UpdateAsync(long membershipId, MembershipUpdateDto dto)
        {
            var m = await _db.UserMemberships.FirstOrDefaultAsync(x => x.MembershipId == membershipId);
            if (m is null) return null;

            m.Role = ParseRole(dto.role);
            await _db.SaveChangesAsync();
            return Map(m);
        }

        public async Task<bool> DeleteAsync(long membershipId)
        {
            var m = await _db.UserMemberships.FirstOrDefaultAsync(x => x.MembershipId == membershipId);
            if (m is null) return false;
            _db.UserMemberships.Remove(m);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
