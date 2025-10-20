namespace GiaPha.Api.Dtos.Tenants
{
    public record TenantCreateDto(string Name, string? Slug);
    public record TenantUpdateDto(string Name, string? Slug);
    public record TenantDto(long TenantId, string Name, string? Slug, DateTime CreatedAt);
}
