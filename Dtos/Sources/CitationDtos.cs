namespace GiaPha.Api.Dtos.Sources
{
    public record CitationCreateDto(
        long sourceId,
        string citedTable,     // "persons" | "events" | "unions" | "parent_child"
        long citedId,
        string? pageOrRef = null,
        string? quoteExcerpt = null
    );

    public record CitationDto(
        long citationId,
        long sourceId,
        string citedTable,
        long citedId,
        string? pageOrRef,
        string? quoteExcerpt,
        DateTime createdAt
    );
}
