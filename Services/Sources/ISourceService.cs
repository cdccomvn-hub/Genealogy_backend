using GiaPha.Api.Dtos.Sources;

namespace GiaPha.Api.Services.Sources
{
    public interface ISourceService
    {
        Task<SourceDto> CreateAsync(SourceCreateDto dto);
        Task<SourceDto?> GetByIdAsync(long id);
        Task<IReadOnlyList<SourceDto>> GetAllAsync(long tenantId, int page = 1, int pageSize = 100, string? q = null);
        Task<SourceDto?> UpdateAsync(long id, SourceUpdateDto dto);
        Task<bool> DeleteAsync(long id);
    }
}
