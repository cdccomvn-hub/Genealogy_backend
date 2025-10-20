using GiaPha.Api.Dtos.Relations;

namespace GiaPha.Api.Services.Relations
{
    public interface IParentChildService
    {
        Task<ParentChildDto> CreateAsync(ParentChildCreateDto dto);
        Task<ParentChildDto?> GetByIdAsync(long id);
        Task<IReadOnlyList<ParentChildDto>> GetAllAsync(long tenantId, int page = 1, int pageSize = 100, long? parentId = null, long? childId = null);
        Task<ParentChildDto?> UpdateAsync(long id, ParentChildUpdateDto dto);
        Task<bool> DeleteAsync(long id);
    }
}
