namespace GiaPha.Api.Models.Sources
{
    public enum SourceType { book, registry, oral, photo, file, url, other }

    public class Source
    {
        public long SourceId { get; set; }
        public long TenantId { get; set; }
        public string Title { get; set; } = default!;
        public SourceType SourceType { get; set; } = SourceType.other;
        public string? Url { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
