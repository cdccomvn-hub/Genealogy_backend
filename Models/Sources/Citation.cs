namespace GiaPha.Api.Models.Sources
{
    public enum CitedTable { persons, events, unions, parent_child }

    public class Citation
    {
        public long CitationId { get; set; }
        public long SourceId { get; set; }
        public CitedTable CitedTable { get; set; }
        public long CitedId { get; set; }
        public string? PageOrRef { get; set; }
        public string? QuoteExcerpt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
