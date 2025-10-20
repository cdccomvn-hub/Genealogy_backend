namespace GiaPha.Api.Models.Events
{
    public class EventType
    {
        public int EventTypeId { get; set; }
        public string Code { get; set; } = default!;   
        public string Label { get; set; } = default!;
    }
}
