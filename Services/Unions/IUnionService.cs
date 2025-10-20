using GiaPha.Api.Dtos.Unions;

namespace GiaPha.Api.Services.Unions
{
    public interface IUnionService
    {
        Task<UnionDto> CreateAsync(UnionCreateDto dto);
        Task<UnionDto?> GetByIdAsync(long id);
        Task<IReadOnlyList<UnionDto>> GetAllAsync(long tenantId, int page = 1, int pageSize = 50, long? personId = null);
        Task<UnionDto?> UpdateAsync(long id, UnionUpdateDto dto);
        Task<bool> DeleteAsync(long id);
    }
}
