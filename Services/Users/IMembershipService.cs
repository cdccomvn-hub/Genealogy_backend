using GiaPha.Api.Dtos.Users;

namespace GiaPha.Api.Services.Users
{
    public interface IMembershipService
    {
        Task<MembershipDto> CreateAsync(MembershipCreateDto dto);
        Task<IReadOnlyList<MembershipDto>> GetByUserAsync(long userId);
        Task<IReadOnlyList<MembershipDto>> GetByTenantAsync(long tenantId);
        Task<MembershipDto?> UpdateAsync(long membershipId, MembershipUpdateDto dto);
        Task<bool> DeleteAsync(long membershipId);
    }
}
