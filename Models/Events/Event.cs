namespace GiaPha.Api.Models.Events
{
    public enum DatePrecision { exact, year, about, range }

    public class Event
    {
        public long EventId { get; set; }
        public long TenantId { get; set; }
        public int EventTypeId { get; set; }
        public DateOnly? DateFrom { get; set; }
        public DateOnly? DateTo { get; set; }
        public DatePrecision DatePrecision { get; set; } = DatePrecision.exact;
        public long? PlaceId { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
