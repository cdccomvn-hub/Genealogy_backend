using GiaPha.Api.Data;
using GiaPha.Api.Dtos.Events;
using GiaPha.Api.Models.Events;
using Microsoft.EntityFrameworkCore;

namespace GiaPha.Api.Services.Events
{
    public class EventService : IEventService
    {
        private readonly AppDbContext _db;
        public EventService(AppDbContext db) => _db = db;

        private static EventDto Map(Event e, string eventTypeCode) => new(
            e.EventId, e.TenantId, e.EventTypeId, eventTypeCode,
            e.DateFrom, e.DateTo, e.DatePrecision.ToString(), e.PlaceId, e.Notes, e.CreatedAt
        );

        private static DatePrecision ParsePrecision(string? s)
            => Enum.TryParse<DatePrecision>(s, true, out var p) ? p : DatePrecision.exact;

        private async Task<string> ValidateEventAsync(long tenantId, int eventTypeId, long? placeId)
        {
            var et = await _db.EventTypes.AsNoTracking().FirstOrDefaultAsync(x => x.EventTypeId == eventTypeId);
            if (et is null) throw new InvalidOperationException($"EventType not found: {eventTypeId}");

            if (placeId.HasValue)
            {
                var placeExists = await _db.Places.AsNoTracking().AnyAsync(x => x.PlaceId == placeId.Value);
                if (!placeExists) throw new InvalidOperationException($"Place not found: {placeId}");
            }

            // Kiểm tra tenant tồn tại (tối thiểu theo Tenants)
            var tenantExists = await _db.Tenants.AsNoTracking().AnyAsync(x => x.TenantId == tenantId);
            if (!tenantExists) throw new InvalidOperationException($"Tenant not found: {tenantId}");

            return et.Code;
        }

        public async Task<EventDto> CreateAsync(EventCreateDto dto)
        {
            var code = await ValidateEventAsync(dto.tenantId, dto.eventTypeId, dto.placeId);

            var entity = new Event
            {
                TenantId = dto.tenantId,
                EventTypeId = dto.eventTypeId,
                DateFrom = dto.dateFrom,
                DateTo = dto.dateTo,
                DatePrecision = ParsePrecision(dto.datePrecision),
                PlaceId = dto.placeId,
                Notes = dto.notes
            };

            _db.Events.Add(entity);
            await _db.SaveChangesAsync();
            return Map(entity, code);
        }

        public async Task<EventDto?> GetByIdAsync(long id)
        {
            var e = await _db.Events.AsNoTracking().FirstOrDefaultAsync(x => x.EventId == id);
            if (e is null) return null;
            var code = await _db.EventTypes.Where(t => t.EventTypeId == e.EventTypeId).Select(t => t.Code).FirstAsync();
            return Map(e, code);
        }

        public async Task<IReadOnlyList<EventDto>> GetAllAsync(
            long tenantId, int page = 1, int pageSize = 100, int? eventTypeId = null,
            DateOnly? from = null, DateOnly? to = null, long? personId = null, long? unionId = null)
        {
            var q = _db.Events.AsNoTracking().Where(x => x.TenantId == tenantId);

            if (eventTypeId.HasValue) q = q.Where(x => x.EventTypeId == eventTypeId.Value);
            if (from.HasValue)       q = q.Where(x => x.DateFrom >= from.Value || (x.DateTo != null && x.DateTo >= from.Value));
            if (to.HasValue)         q = q.Where(x => x.DateFrom <= to.Value   || (x.DateTo != null && x.DateTo <= to.Value));

            // nếu lọc theo person/union thì join qua event_links
            if (personId.HasValue || unionId.HasValue)
            {
                var linkQ = _db.EventLinks.AsNoTracking().AsQueryable();
                if (personId.HasValue) linkQ = linkQ.Where(l => l.PersonId == personId.Value);
                if (unionId.HasValue)  linkQ = linkQ.Where(l => l.UnionId  == unionId.Value);

                q = from e in q
                    join l in linkQ on e.EventId equals l.EventId
                    select e;
            }

            var list = await q
                .OrderByDescending(x => x.EventId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // lấy map code cho mỗi event
            var typeDict = await _db.EventTypes.AsNoTracking().ToDictionaryAsync(t => t.EventTypeId, t => t.Code);
            return list.Select(e => Map(e, typeDict[e.EventTypeId])).ToList();
        }

        public async Task<EventDto?> UpdateAsync(long id, EventUpdateDto dto)
        {
            var e = await _db.Events.FirstOrDefaultAsync(x => x.EventId == id);
            if (e is null) return null;

            int newTypeId = dto.eventTypeId ?? e.EventTypeId;
            long? newPlace = dto.placeId ?? e.PlaceId;

            var code = await ValidateEventAsync(e.TenantId, newTypeId, newPlace);

            e.EventTypeId = newTypeId;
            e.DateFrom = dto.dateFrom ?? e.DateFrom;
            e.DateTo = dto.dateTo ?? e.DateTo;
            if (dto.datePrecision != null) e.DatePrecision = ParsePrecision(dto.datePrecision);
            e.PlaceId = newPlace;
            e.Notes = dto.notes ?? e.Notes;

            await _db.SaveChangesAsync();
            return Map(e, code);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            // xoá links trước (cascade đã bật theo FK event_id -> cascade)
            var e = await _db.Events.FirstOrDefaultAsync(x => x.EventId == id);
            if (e is null) return false;
            _db.Events.Remove(e);
            await _db.SaveChangesAsync();
            return true;
        }

        // ===== Links =====
        private async Task ValidateLinkAsync(long eventId, long? personId, long? unionId)
        {
            var ev = await _db.Events.AsNoTracking().FirstOrDefaultAsync(x => x.EventId == eventId);
            if (ev is null) throw new InvalidOperationException($"Event not found: {eventId}");

            if (personId is null && unionId is null)
                throw new InvalidOperationException("Either personId or unionId must be provided.");

            if (personId.HasValue)
            {
                var p = await _db.Persons.AsNoTracking().FirstOrDefaultAsync(x => x.PersonId == personId.Value);
                if (p is null) throw new InvalidOperationException($"Person not found: {personId}");
                if (p.TenantId != ev.TenantId) throw new InvalidOperationException("Tenant mismatch (event vs person).");
            }

            if (unionId.HasValue)
            {
                var u = await _db.Unions.AsNoTracking().FirstOrDefaultAsync(x => x.UnionId == unionId.Value);
                if (u is null) throw new InvalidOperationException($"Union not found: {unionId}");
                if (u.TenantId != ev.TenantId) throw new InvalidOperationException("Tenant mismatch (event vs union).");
            }
        }

        public async Task<EventLinkDto> AddLinkAsync(EventLinkCreateDto dto)
        {
            await ValidateLinkAsync(dto.eventId, dto.personId, dto.unionId);

            var link = new EventLink
            {
                EventId = dto.eventId,
                PersonId = dto.personId,
                UnionId = dto.unionId,
                Role = string.IsNullOrWhiteSpace(dto.role) ? null : dto.role!.Trim()
            };
            _db.EventLinks.Add(link);
            await _db.SaveChangesAsync();
            return new EventLinkDto(link.EventLinkId, link.EventId, link.PersonId, link.UnionId, link.Role);
        }

        public async Task<IReadOnlyList<EventLinkDto>> GetLinksAsync(long eventId)
        {
            var list = await _db.EventLinks.AsNoTracking().Where(x => x.EventId == eventId).ToListAsync();
            return list.Select(l => new EventLinkDto(l.EventLinkId, l.EventId, l.PersonId, l.UnionId, l.Role)).ToList();
        }

        public async Task<bool> RemoveLinkAsync(long eventLinkId)
        {
            var l = await _db.EventLinks.FirstOrDefaultAsync(x => x.EventLinkId == eventLinkId);
            if (l is null) return false;
            _db.EventLinks.Remove(l);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
