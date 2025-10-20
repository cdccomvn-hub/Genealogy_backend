namespace GiaPha.Api.Dtos.Unions
{
    public record UnionCreateDto(
        long tenantId,
        long partner1Id,
        long partner2Id,
        string unionType = "marriage",
        DateOnly? startDate = null,
        DateOnly? endDate = null,
        string? notes = null
    );

    public record UnionUpdateDto(
        long? partner1Id = null,
        long? partner2Id = null,
        string? unionType = null,
        DateOnly? startDate = null,
        DateOnly? endDate = null,
        string? notes = null
    );

    public record UnionDto(
        long unionId,
        long tenantId,
        long partner1Id,
        long partner2Id,
        string unionType,
        DateOnly? startDate,
        DateOnly? endDate,
        string? notes,
        DateTime createdAt
    );
}
