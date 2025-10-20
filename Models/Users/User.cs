namespace GiaPha.Api.Models.Users
{
    public class User
    {
        public long UserId { get; set; }
        public long TenantId{ get; set; }
        public string Email { get; set; } = default!;
        public string FullName { get; set; } = default!;
        public string Password{ get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
    }
}
