namespace GiaPha.Api.Models.Users
{
    public enum TenantRole { owner, editor, viewer }

    public class UserMembership
    {
        public long MembershipId { get; set; }
        public long UserId { get; set; }
        public long TenantId { get; set; }
        public TenantRole Role { get; set; } = TenantRole.viewer;
        public DateTime CreatedAt { get; set; }
    }
}
