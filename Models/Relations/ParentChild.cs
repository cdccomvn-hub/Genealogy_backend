namespace GiaPha.Api.Models.Relations
{
    public enum ParentChildType { biological, adoptive, step, guardian, other }

    public class ParentChild
    {
        public long LinkId { get; set; }
        public long TenantId { get; set; }
        public long ParentId { get; set; }
        public long ChildId { get; set; }
        public ParentChildType RelationshipType { get; set; } = ParentChildType.biological;
        public long? UnionId { get; set; }   // nếu là con trong một hôn phối cụ thể
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
