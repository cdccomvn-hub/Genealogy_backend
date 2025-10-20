using GiaPha.Api.Dtos.Places;

namespace GiaPha.Api.Services.Places
{
    public interface IPlaceService
    {
        Task<PlaceDto> CreateAsync(PlaceCreateDto dto);
        Task<PlaceDto?> GetByIdAsync(long id);
        Task<IReadOnlyList<PlaceDto>> GetAllAsync(long? tenantId, int page = 1, int pageSize = 100, long? parentId = null, string? q = null);
        Task<PlaceDto?> UpdateAsync(long id, PlaceUpdateDto dto);
        Task<bool> DeleteAsync(long id);
    }
}
