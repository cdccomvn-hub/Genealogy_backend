using GiaPha.Api.Data;
using GiaPha.Api.Dtos.Sources;
using GiaPha.Api.Models.Sources;
using Microsoft.EntityFrameworkCore;

namespace GiaPha.Api.Services.Sources
{
    public class CitationService : ICitationService
    {
        private readonly AppDbContext _db;
        public CitationService(AppDbContext db) => _db = db;

        private static CitedTable ParseTable(string s)
        {
            if (!Enum.TryParse<CitedTable>(s, true, out var t))
                throw new InvalidOperationException("citedTable must be one of: persons, events, unions, parent_child");
            return t;
        }

        private static CitationDto Map(Citation e) => new(
            e.CitationId, e.SourceId, e.CitedTable.ToString(), e.CitedId, e.PageOrRef, e.QuoteExcerpt, e.CreatedAt
        );

        private async Task<(long tenantId, CitedTable t)> ValidateAndGetTenantAsync(long sourceId, string citedTable, long citedId)
        {
            var s = await _db.Sources.AsNoTracking().FirstOrDefaultAsync(x => x.SourceId == sourceId);
            if (s is null) throw new InvalidOperationException($"Source not found: {sourceId}");

            var table = ParseTable(citedTable);
            long targetTenant;

            switch (table)
            {
                case CitedTable.persons:
                    var p = await _db.Persons.AsNoTracking().Where(x => x.PersonId == citedId)
                        .Select(x => x.TenantId).FirstOrDefaultAsync();
                    if (p == 0) throw new InvalidOperationException($"Person not found: {citedId}");
                    targetTenant = p;
                    break;

                case CitedTable.events:
                    var e = await _db.Events.AsNoTracking().Where(x => x.EventId == citedId)
                        .Select(x => x.TenantId).FirstOrDefaultAsync();
                    if (e == 0) throw new InvalidOperationException($"Event not found: {citedId}");
                    targetTenant = e;
                    break;

                case CitedTable.unions:
                    var u = await _db.Unions.AsNoTracking().Where(x => x.UnionId == citedId)
                        .Select(x => x.TenantId).FirstOrDefaultAsync();
                    if (u == 0) throw new InvalidOperationException($"Union not found: {citedId}");
                    targetTenant = u;
                    break;

                case CitedTable.parent_child:
                    var pc = await _db.ParentChilds.AsNoTracking().Where(x => x.LinkId == citedId)
                        .Select(x => x.TenantId).FirstOrDefaultAsync();
                    if (pc == 0) throw new InvalidOperationException($"ParentChild link not found: {citedId}");
                    targetTenant = pc;
                    break;

                default:
                    throw new InvalidOperationException("Unsupported cited table.");
            }

            if (targetTenant != s.TenantId)
                throw new InvalidOperationException("Tenant mismatch between source and cited record.");

            return (s.TenantId, table);
        }

        public async Task<CitationDto> CreateAsync(CitationCreateDto dto)
        {
            var (_, table) = await ValidateAndGetTenantAsync(dto.sourceId, dto.citedTable, dto.citedId);

            var entity = new Citation
            {
                SourceId = dto.sourceId,
                CitedTable = table,
                CitedId = dto.citedId,
                PageOrRef = string.IsNullOrWhiteSpace(dto.pageOrRef) ? null : dto.pageOrRef!.Trim(),
                QuoteExcerpt = dto.quoteExcerpt
            };
            _db.Citations.Add(entity);
            await _db.SaveChangesAsync();
            return Map(entity);
        }

        public async Task<IReadOnlyList<CitationDto>> GetBySourceAsync(long sourceId)
        {
            var list = await _db.Citations.AsNoTracking().Where(x => x.SourceId == sourceId)
                .OrderByDescending(x => x.CitationId).ToListAsync();
            return list.Select(Map).ToList();
        }

        public async Task<IReadOnlyList<CitationDto>> GetByTargetAsync(string citedTable, long citedId)
        {
            var t = ParseTable(citedTable);
            var list = await _db.Citations.AsNoTracking()
                .Where(x => x.CitedTable == t && x.CitedId == citedId)
                .OrderByDescending(x => x.CitationId)
                .ToListAsync();
            return list.Select(Map).ToList();
        }

        public async Task<bool> DeleteAsync(long citationId)
        {
            var e = await _db.Citations.FirstOrDefaultAsync(x => x.CitationId == citationId);
            if (e is null) return false;
            _db.Citations.Remove(e);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
