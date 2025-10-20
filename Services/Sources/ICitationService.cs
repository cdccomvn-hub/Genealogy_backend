using GiaPha.Api.Dtos.Sources;

namespace GiaPha.Api.Services.Sources
{
    public interface ICitationService
    {
        Task<CitationDto> CreateAsync(CitationCreateDto dto);
        Task<IReadOnlyList<CitationDto>> GetBySourceAsync(long sourceId);
        Task<IReadOnlyList<CitationDto>> GetByTargetAsync(string citedTable, long citedId);
        Task<bool> DeleteAsync(long citationId);
    }
}
