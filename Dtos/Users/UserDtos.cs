namespace GiaPha.Api.Dtos.Users
{
    public record UserCreateDto(long tenant_id,string email, string fullName,string password, bool isActive = true);
    public record UserUpdateDto(string? fullName = null,string NewPassword = null, bool? isActive = null);

    public record UserDto(long userId, string email, string fullName, bool isActive, DateTime createdAt);

    public record MembershipCreateDto(long userId, long tenantId, string role = "viewer");
    public record MembershipUpdateDto(string role);
    public record MembershipDto(long membershipId, long userId, long tenantId, string role, DateTime createdAt);
}
