namespace GiaPha.Api.Models.Media
{
    public class MediaLink
    {
        public long MediaLinkId { get; set; }
        public long MediaId { get; set; }

        public long? PersonId { get; set; }   // ít nhất 1 trong 3 phải có
        public long? UnionId { get; set; }
        public long? EventId { get; set; }

        public string? Role { get; set; }     // portrait, document, group_photo...
    }
}
