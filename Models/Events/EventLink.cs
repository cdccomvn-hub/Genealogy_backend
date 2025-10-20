namespace GiaPha.Api.Models.Events
{
    public class EventLink
    {
        public long EventLinkId { get; set; }
        public long EventId { get; set; }
        public long? PersonId { get; set; }   
        public long? UnionId { get; set; }
        public string? Role { get; set; }     
    }
}
