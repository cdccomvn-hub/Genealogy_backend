using System.Text.RegularExpressions;
using GiaPha.Api.Data;
using GiaPha.Api.Dtos.Users;
using GiaPha.Api.Models.Users;
using Microsoft.EntityFrameworkCore;

namespace GiaPha.Api.Services.Users
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _db;
        public UserService(AppDbContext db) => _db = db;

        private static UserDto Map(User u) => new(u.UserId, u.Email, u.FullName, u.IsActive, u.CreatedAt);
        private static bool IsEmail(string s) =>
            Regex.IsMatch(s, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        public async Task<UserDto> CreateAsync(UserCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.email) || !IsEmail(dto.email))
                throw new InvalidOperationException("Invalid email.");
            var email = dto.email.Trim().ToLowerInvariant();

            var exists = await _db.Users.AnyAsync(x => x.Email == email);
            if (exists) throw new InvalidOperationException("Email already exists.");

            var entity = new User
            {
                TenantId = dto.tenant_id,
                Email = dto.email,
                FullName = string.IsNullOrWhiteSpace(dto.fullName) ? email : dto.fullName.Trim(),
                Password = BCrypt.Net.BCrypt.HashPassword(dto.password.Trim(), workFactor: 12),
                IsActive = dto.isActive
            };
            _db.Users.Add(entity);
            await _db.SaveChangesAsync();

            return Map(entity);
        }

        public async Task<UserDto?> GetByIdAsync(long id)
        {
            var u = await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == id);
            return u is null ? null : Map(u);
        }

        public async Task<IReadOnlyList<UserDto>> GetAllAsync(int page = 1, int pageSize = 100, string? q = null, bool? active = null)
        {
            var query = _db.Users.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim().ToLowerInvariant();
                query = query.Where(x => x.Email.Contains(q) || x.FullName.ToLower().Contains(q));
            }
            if (active.HasValue) query = query.Where(x => x.IsActive == active.Value);

            var list = await query.OrderByDescending(x => x.UserId)
                                  .Skip((page - 1) * pageSize)
                                  .Take(pageSize)
                                  .ToListAsync();
            return list.Select(Map).ToList();
        }

        public async Task<UserDto?> UpdateAsync(long id, UserUpdateDto dto)
        {
            var u = await _db.Users.FirstOrDefaultAsync(x => x.UserId == id);
            if (u is null) return null;

            if (!string.IsNullOrWhiteSpace(dto.fullName)) u.FullName = dto.fullName.Trim();
            if (dto.isActive.HasValue) u.IsActive = dto.isActive.Value;

            if (!string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                if (dto.NewPassword.Length < 8) throw new InvalidOperationException("Password must be at least 8 characters.");
                u.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword.Trim(), workFactor: 12);
            }

            await _db.SaveChangesAsync();
            return Map(u);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var u = await _db.Users.FirstOrDefaultAsync(x => x.UserId == id);
            if (u is null) return false;
            _db.Users.Remove(u); // cascade xoá memberships
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
