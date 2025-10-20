using BCrypt.Net;
using GiaPha.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GiaPha.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AuthController(AppDbContext db) => _db = db;

        public record LoginDto(string email, string password, long tenantId, bool rememberMe = true);

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var email = dto.email?.Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(dto.password))
                return BadRequest(new { error = "Email/password is required" });

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email && u.IsActive);
            if (user is null || string.IsNullOrEmpty(user.Password) || !BCrypt.Net.BCrypt.Verify(dto.password, user.Password))
                return Unauthorized(new { error = "Invalid email or password" });

            // kiểm tra membership với tenant được chọn
            var mem = await _db.UserMemberships
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.UserId == user.UserId && m.TenantId == dto.tenantId);
            if (mem is null)
                return Forbid(); // hoặc 403 với message

            // tạo claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),   // sub
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.FullName ?? user.Email),
                new Claim("tenant_id", mem.TenantId.ToString()),
                new Claim(ClaimTypes.Role, mem.Role.ToString()) // owner/editor/viewer
            };

            var id = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(id);

            var props = new AuthenticationProperties
            {
                IsPersistent = dto.rememberMe,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(dto.rememberMe ? 7 : 1)
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, props);

            return Ok(new
            {
                userId = user.UserId,
                email = user.Email,
                fullName = user.FullName,
                tenantId = mem.TenantId,
                role = mem.Role.ToString()
            });
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Ok(new { message = "Signed out" });
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            var uid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var email = User.FindFirstValue(ClaimTypes.Email);
            var name = User.FindFirstValue(ClaimTypes.Name);
            var tenantId = User.FindFirstValue("tenant_id");
            var role = User.FindFirstValue(ClaimTypes.Role);

            return Ok(new
            {
                userId = uid,
                email,
                fullName = name,
                tenantId,
                role
            });
        }

        public record SwitchTenantDto(long tenantId);

        [Authorize]
        [HttpPost("switch-tenant")]
        public async Task<IActionResult> SwitchTenant([FromBody] SwitchTenantDto dto)
        {
            var uid = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var mem = await _db.UserMemberships
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.UserId == uid && m.TenantId == dto.tenantId);
            if (mem is null) return Forbid();

            // re-issue cookie với tenant/role mới
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, uid.ToString()),
                new Claim(ClaimTypes.Email, User.FindFirstValue(ClaimTypes.Email)!),
                new Claim(ClaimTypes.Name, User.FindFirstValue(ClaimTypes.Name)!),
                new Claim("tenant_id", mem.TenantId.ToString()),
                new Claim(ClaimTypes.Role, mem.Role.ToString())
            };
            var id = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(id);

            // giữ nguyên thời hạn cũ nếu có
            var props = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
            };
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, props);

            return Ok(new { tenantId = mem.TenantId, role = mem.Role.ToString() });
        }
    }
}
