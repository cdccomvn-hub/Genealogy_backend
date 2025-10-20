namespace GiaPha.Api.Models.Tenants
{
    public class Tenant
    {
        public long TenantId { get; set; }
        public string Name { get; set; } = default!;
        public string? Slug { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
