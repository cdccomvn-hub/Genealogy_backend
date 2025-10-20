namespace GiaPha.Api.Dtos.Places
{
    public record PlaceCreateDto(
        string name,
        string type = "other",
        long? tenantId = null,
        long? parentId = null,
        decimal? lat = null,
        decimal? lng = null
    );

    public record PlaceUpdateDto(
        string? name = null,
        string? type = null,
        long? parentId = null,
        decimal? lat = null,
        decimal? lng = null
    );

    public record PlaceDto(
        long placeId,
        long? tenantId,
        string name,
        string type,
        long? parentId,
        decimal? lat,
        decimal? lng,
        DateTime createdAt
    );
}
