namespace GiaPha.Api.Models.Media
{
    public class Media
    {
        public long MediaId { get; set; }
        public long TenantId { get; set; }

        public string Title { get; set; } = default!;
        public string MimeType { get; set; } = default!;
        public string Url { get; set; } = default!;

        public DateOnly? TakenDate { get; set; }
        public long? PlaceId { get; set; }

        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
