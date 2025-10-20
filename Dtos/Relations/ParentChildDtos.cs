namespace GiaPha.Api.Dtos.Relations
{
    public record ParentChildCreateDto(
        long tenantId,
        long parentId,
        long childId,
        string relationshipType = "biological",
        long? unionId = null,
        string? notes = null
    );

    public record ParentChildUpdateDto(
        long? parentId = null,
        long? childId = null,
        string? relationshipType = null,
        long? unionId = null,
        string? notes = null
    );

    public record ParentChildDto(
        long linkId,
        long tenantId,
        long parentId,
        long childId,
        string relationshipType,
        long? unionId,
        string? notes,
        DateTime createdAt
    );
}
