namespace GiaPha.Api.Dtos.Events
{
    // EventTypes
    public record EventTypeCreateDto(string code, string label);
    public record EventTypeDto(int eventTypeId, string code, string label);

    // Events
    public record EventCreateDto(
        long tenantId,
        int eventTypeId,
        DateOnly? dateFrom = null,
        DateOnly? dateTo = null,
        string datePrecision = "exact",
        long? placeId = null,
        string? notes = null
    );

    public record EventUpdateDto(
        int? eventTypeId = null,
        DateOnly? dateFrom = null,
        DateOnly? dateTo = null,
        string? datePrecision = null,
        long? placeId = null,
        string? notes = null
    );

    public record EventDto(
        long eventId,
        long tenantId,
        int eventTypeId,
        string eventTypeCode,
        DateOnly? dateFrom,
        DateOnly? dateTo,
        string datePrecision,
        long? placeId,
        string? notes,
        DateTime createdAt
    );

    // EventLinks
    public record EventLinkCreateDto(
        long eventId,
        long? personId = null,
        long? unionId = null,
        string? role = null
    );

    public record EventLinkDto(
        long eventLinkId,
        long eventId,
        long? personId,
        long? unionId,
        string? role
    );
}
