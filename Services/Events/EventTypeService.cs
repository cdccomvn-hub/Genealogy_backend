using GiaPha.Api.Data;
using GiaPha.Api.Dtos.Events;
using GiaPha.Api.Models.Events;
using Microsoft.EntityFrameworkCore;

namespace GiaPha.Api.Services.Events
{
    public class EventTypeService : IEventTypeService
    {
        private readonly AppDbContext _db;
        public EventTypeService(AppDbContext db) => _db = db;

        public async Task<IReadOnlyList<EventTypeDto>> GetAllAsync()
            => await _db.EventTypes.AsNoTracking()
                .OrderBy(x => x.EventTypeId)
                .Select(x => new EventTypeDto(x.EventTypeId, x.Code, x.Label))
                .ToListAsync();

        public async Task<EventTypeDto?> GetByIdAsync(int id)
        {
            var x = await _db.EventTypes.AsNoTracking().FirstOrDefaultAsync(e => e.EventTypeId == id);
            return x is null ? null : new EventTypeDto(x.EventTypeId, x.Code, x.Label);
        }

        public async Task<EventTypeDto> CreateAsync(EventTypeCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.code) || string.IsNullOrWhiteSpace(dto.label))
                throw new InvalidOperationException("code/label is required.");

            var exists = await _db.EventTypes.AnyAsync(e => e.Code == dto.code);
            if (exists) throw new InvalidOperationException("Event type code already exists.");

            var et = new EventType { Code = dto.code.Trim(), Label = dto.label.Trim() };
            _db.EventTypes.Add(et);
            await _db.SaveChangesAsync();
            return new EventTypeDto(et.EventTypeId, et.Code, et.Label);
        }
    }
}
