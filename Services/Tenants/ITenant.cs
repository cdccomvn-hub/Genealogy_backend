using GiaPha.Api.Dtos.Tenants;

namespace GiaPha.Api.Services.Tenants
{
    public interface ITenantService
    {
        Task<TenantDto> CreateAsync(TenantCreateDto dto);
        Task<TenantDto?> GetByIdAsync(long id);
        Task<IReadOnlyList<TenantDto>> GetAllAsync(int page = 1, int pageSize = 50, string? q = null);
        Task<TenantDto?> UpdateAsync(long id, TenantUpdateDto dto);
        Task<bool> DeleteAsync(long id);
    }
}
