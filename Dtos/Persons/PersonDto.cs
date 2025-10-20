namespace GiaPha.Api.Dtos.Persons
{
    public record PersonNameReq(string fullName, string? script, string nameType = "other", bool isPrimary = false);

    public record PersonCreateDto(
        long tenantId,
        string? givenName,
        string? middleName,
        string? surname,
        string? nameLocal,
        string sex = "unknown",
        DateOnly? birthDate = null,
        string birthDatePrecision = "exact",
        DateOnly? deathDate = null,
        string deathDatePrecision = "exact",
        string privacyLevel = "family",
        string? notes = null,
        List<PersonNameReq>? names = null
    );

    public record PersonUpdateDto(
        string? givenName,
        string? middleName,
        string? surname,
        string? nameLocal,
        string sex = "unknown",
        DateOnly? birthDate = null,
        string birthDatePrecision = "exact",
        DateOnly? deathDate = null,
        string deathDatePrecision = "exact",
        string privacyLevel = "family",
        string? notes = null,
        List<PersonNameReq>? names = null
    );

    public record PersonNameDto(long nameId, string fullName, string? script, string nameType, bool isPrimary);
    public record PersonDto(
        long personId,
        long tenantId,
        string? givenName,
        string? middleName,
        string? surname,
        string? nameLocal,
        string sex,
        DateOnly? birthDate,
        string birthDatePrecision,
        DateOnly? deathDate,
        string deathDatePrecision,
        string privacyLevel,
        string? notes,
        DateTime createdAt,
        DateTime updatedAt,
        List<PersonNameDto> names
    );
}
