namespace GiaPha.Api.Dtos.Media
{
    public record MediaCreateDto(
        long tenantId,
        string title,
        string mimeType,
        string url,
        DateOnly? takenDate = null,
        long? placeId = null,
        string? notes = null
    );

    public record MediaUpdateDto(
        string? title = null,
        string? mimeType = null,
        string? url = null,
        DateOnly? takenDate = null,
        long? placeId = null,
        string? notes = null
    );

    public record MediaDto(
        long mediaId,
        long tenantId,
        string title,
        string mimeType,
        string url,
        DateOnly? takenDate,
        long? placeId,
        string? notes,
        DateTime createdAt
    );

    public record MediaLinkCreateDto(
        long mediaId,
        long? personId = null,
        long? unionId = null,
        long? eventId = null,
        string? role = null
    );

    public record MediaLinkDto(
        long mediaLinkId,
        long mediaId,
        long? personId,
        long? unionId,
        long? eventId,
        string? role
    );
}
