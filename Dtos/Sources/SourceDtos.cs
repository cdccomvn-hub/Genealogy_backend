namespace GiaPha.Api.Dtos.Sources
{
    public record SourceCreateDto(
        long tenantId,
        string title,
        string sourceType = "other",
        string? url = null,
        string? notes = null
    );

    public record SourceUpdateDto(
        string? title = null,
        string? sourceType = null,
        string? url = null,
        string? notes = null
    );

    public record SourceDto(
        long sourceId,
        long tenantId,
        string title,
        string sourceType,
        string? url,
        string? notes,
        DateTime createdAt
    );
}
