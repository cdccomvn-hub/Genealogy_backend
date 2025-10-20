using GiaPha.Api.Dtos.Users;

namespace GiaPha.Api.Services.Users
{
    public interface IUserService
    {
        Task<UserDto> CreateAsync(UserCreateDto dto);
        Task<UserDto?> GetByIdAsync(long id);
        Task<IReadOnlyList<UserDto>> GetAllAsync(int page = 1, int pageSize = 100, string? q = null, bool? active = null);
        Task<UserDto?> UpdateAsync(long id, UserUpdateDto dto);
        Task<bool> DeleteAsync(long id);
    }
}
