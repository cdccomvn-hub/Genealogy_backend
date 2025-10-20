using GiaPha.Api.Dtos.Events;

namespace GiaPha.Api.Services.Events
{
    public interface IEventService
    {
        Task<EventDto> CreateAsync(EventCreateDto dto);
        Task<EventDto?> GetByIdAsync(long id);
        Task<IReadOnlyList<EventDto>> GetAllAsync(
            long tenantId, int page = 1, int pageSize = 100, int? eventTypeId = null,
            DateOnly? from = null, DateOnly? to = null, long? personId = null, long? unionId = null);
        Task<EventDto?> UpdateAsync(long id, EventUpdateDto dto);
        Task<bool> DeleteAsync(long id);

        // Links
        Task<EventLinkDto> AddLinkAsync(EventLinkCreateDto dto);
        Task<IReadOnlyList<EventLinkDto>> GetLinksAsync(long eventId);
        Task<bool> RemoveLinkAsync(long eventLinkId);
    }
}
