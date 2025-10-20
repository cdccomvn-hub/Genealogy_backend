namespace GiaPha.Api.Models.Unions
{
    public enum UnionType { marriage, partnership, other }

    public class Union
    {
        public long UnionId { get; set; }
        public long TenantId { get; set; }
        public long Partner1Id { get; set; }
        public long Partner2Id { get; set; }

        public DateOnly? StartDate { get; set; }   // ngày cưới/bắt đầu
        public DateOnly? EndDate { get; set; }     // ly hôn/kết thúc
        public UnionType UnionType { get; set; } = UnionType.marriage;

        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
