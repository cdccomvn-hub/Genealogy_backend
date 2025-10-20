using GiaPha.Api.Dtos.Events;

namespace GiaPha.Api.Services.Events
{
    public interface IEventTypeService
    {
        Task<IReadOnlyList<EventTypeDto>> GetAllAsync();
        Task<EventTypeDto?> GetByIdAsync(int id);
        Task<EventTypeDto> CreateAsync(EventTypeCreateDto dto); // cho phép thêm custom
    }
}
