using GiaPha.Api.Dtos.Media;

namespace GiaPha.Api.Services.MediaSrv
{
    public interface IMediaService
    {
        Task<MediaDto> CreateAsync(MediaCreateDto dto);
        Task<MediaDto?> GetByIdAsync(long id);
        Task<IReadOnlyList<MediaDto>> GetAllAsync(long tenantId, int page = 1, int pageSize = 100, string? q = null);
        Task<MediaDto?> UpdateAsync(long id, MediaUpdateDto dto);
        Task<bool> DeleteAsync(long id);

        Task<MediaLinkDto> AddLinkAsync(MediaLinkCreateDto dto);
        Task<IReadOnlyList<MediaLinkDto>> GetLinksAsync(long mediaId);
        Task<bool> RemoveLinkAsync(long mediaLinkId);
    }
}
