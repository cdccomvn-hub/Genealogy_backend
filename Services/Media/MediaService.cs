using GiaPha.Api.Data;
using GiaPha.Api.Dtos.Media;
using Microsoft.EntityFrameworkCore;

namespace GiaPha.Api.Services.MediaSrv
{
    public class MediaService : IMediaService
    {
        private readonly AppDbContext _db;
        public MediaService(AppDbContext db) => _db = db;

        private static MediaDto Map(Models.Media.Media e) => new(
            e.MediaId, e.TenantId, e.Title, e.MimeType, e.Url, e.TakenDate, e.PlaceId, e.Notes, e.CreatedAt
        );

        public async Task<MediaDto> CreateAsync(MediaCreateDto dto)
        {
            // tenant tồn tại
            var tenantExists = await _db.Tenants.AsNoTracking().AnyAsync(x => x.TenantId == dto.tenantId);
            if (!tenantExists) throw new InvalidOperationException($"Tenant not found: {dto.tenantId}");

            // place nếu có
            if (dto.placeId.HasValue)
            {
                var placeExists = await _db.Places.AsNoTracking().AnyAsync(x => x.PlaceId == dto.placeId.Value);
                if (!placeExists) throw new InvalidOperationException($"Place not found: {dto.placeId}");
            }

            var entity = new Models.Media.Media
            {
                TenantId = dto.tenantId,
                Title = dto.title.Trim(),
                MimeType = dto.mimeType.Trim(),
                Url = dto.url.Trim(),
                TakenDate = dto.takenDate,
                PlaceId = dto.placeId,
                Notes = dto.notes
            };
            _db.Medias.Add(entity);
            await _db.SaveChangesAsync();
            return Map(entity);
        }

        public async Task<MediaDto?> GetByIdAsync(long id)
        {
            var e = await _db.Medias.AsNoTracking().FirstOrDefaultAsync(x => x.MediaId == id);
            return e is null ? null : Map(e);
        }

        public async Task<IReadOnlyList<MediaDto>> GetAllAsync(long tenantId, int page = 1, int pageSize = 100, string? q = null)
        {
            var query = _db.Medias.AsNoTracking().Where(x => x.TenantId == tenantId);
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(x => x.Title.Contains(q) || x.Url.Contains(q) || x.MimeType.Contains(q));
            }

            var list = await query.OrderByDescending(x => x.MediaId)
                                  .Skip((page - 1) * pageSize)
                                  .Take(pageSize)
                                  .ToListAsync();
            return list.Select(Map).ToList();
        }

        public async Task<MediaDto?> UpdateAsync(long id, MediaUpdateDto dto)
        {
            var e = await _db.Medias.FirstOrDefaultAsync(x => x.MediaId == id);
            if (e is null) return null;

            if (!string.IsNullOrWhiteSpace(dto.title)) e.Title = dto.title.Trim();
            if (!string.IsNullOrWhiteSpace(dto.mimeType)) e.MimeType = dto.mimeType.Trim();
            if (!string.IsNullOrWhiteSpace(dto.url)) e.Url = dto.url.Trim();

            if (dto.placeId.HasValue)
            {
                var placeExists = await _db.Places.AsNoTracking().AnyAsync(x => x.PlaceId == dto.placeId.Value);
                if (!placeExists) throw new InvalidOperationException($"Place not found: {dto.placeId}");
                e.PlaceId = dto.placeId;
            }
            else if (dto.placeId == null && dto.placeId != e.PlaceId)
            {
                e.PlaceId = null;
            }

            e.TakenDate = dto.takenDate ?? e.TakenDate;
            e.Notes = dto.notes ?? e.Notes;

            await _db.SaveChangesAsync();
            return Map(e);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var e = await _db.Medias.FirstOrDefaultAsync(x => x.MediaId == id);
            if (e is null) return false;
            _db.Medias.Remove(e); // cascade xoá media_links
            await _db.SaveChangesAsync();
            return true;
        }

        // ===== Links =====
        private async Task ValidateLinkAsync(long mediaId, long? personId, long? unionId, long? eventId)
        {
            var m = await _db.Medias.AsNoTracking().FirstOrDefaultAsync(x => x.MediaId == mediaId);
            if (m is null) throw new InvalidOperationException($"Media not found: {mediaId}");

            if (personId is null && unionId is null && eventId is null)
                throw new InvalidOperationException("One of personId/unionId/eventId must be provided.");

            if (personId.HasValue)
            {
                var p = await _db.Persons.AsNoTracking().FirstOrDefaultAsync(x => x.PersonId == personId.Value);
                if (p is null) throw new InvalidOperationException($"Person not found: {personId}");
                if (p.TenantId != m.TenantId) throw new InvalidOperationException("Tenant mismatch (media vs person).");
            }

            if (unionId.HasValue)
            {
                var u = await _db.Unions.AsNoTracking().FirstOrDefaultAsync(x => x.UnionId == unionId.Value);
                if (u is null) throw new InvalidOperationException($"Union not found: {unionId}");
                if (u.TenantId != m.TenantId) throw new InvalidOperationException("Tenant mismatch (media vs union).");
            }

            if (eventId.HasValue)
            {
                var ev = await _db.Events.AsNoTracking().FirstOrDefaultAsync(x => x.EventId == eventId.Value);
                if (ev is null) throw new InvalidOperationException($"Event not found: {eventId}");
                if (ev.TenantId != m.TenantId) throw new InvalidOperationException("Tenant mismatch (media vs event).");
            }
        }

        public async Task<MediaLinkDto> AddLinkAsync(MediaLinkCreateDto dto)
        {
            await ValidateLinkAsync(dto.mediaId, dto.personId, dto.unionId, dto.eventId);

            var link = new Models.Media.MediaLink
            {
                MediaId = dto.mediaId,
                PersonId = dto.personId,
                UnionId = dto.unionId,
                EventId = dto.eventId,
                Role = string.IsNullOrWhiteSpace(dto.role) ? null : dto.role!.Trim()
            };
            _db.MediaLinks.Add(link);
            await _db.SaveChangesAsync();

            return new MediaLinkDto(link.MediaLinkId, link.MediaId, link.PersonId, link.UnionId, link.EventId, link.Role);
        }

        public async Task<IReadOnlyList<MediaLinkDto>> GetLinksAsync(long mediaId)
        {
            var list = await _db.MediaLinks.AsNoTracking()
                .Where(x => x.MediaId == mediaId)
                .OrderByDescending(x => x.MediaLinkId)
                .ToListAsync();

            return list.Select(l => new MediaLinkDto(l.MediaLinkId, l.MediaId, l.PersonId, l.UnionId, l.EventId, l.Role)).ToList();
        }

        public async Task<bool> RemoveLinkAsync(long mediaLinkId)
        {
            var e = await _db.MediaLinks.FirstOrDefaultAsync(x => x.MediaLinkId == mediaLinkId);
            if (e is null) return false;
            _db.MediaLinks.Remove(e);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
