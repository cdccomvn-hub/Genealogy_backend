using GiaPha.Api.Dtos.Users;
using GiaPha.Api.Services.Users;
using Microsoft.AspNetCore.Mvc;

namespace GiaPha.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembershipsController : ControllerBase
    {
        private readonly IMembershipService _svc;
        public MembershipsController(IMembershipService svc) => _svc = svc;

        [HttpPost]
        public async Task<ActionResult<MembershipDto>> Create([FromBody] MembershipCreateDto dto)
        {
            try
            {
                var created = await _svc.CreateAsync(dto);
                return CreatedAtAction(nameof(GetByUser), new { userId = created.userId }, created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("by-user/{userId:long}")]
        public async Task<ActionResult<IEnumerable<MembershipDto>>> GetByUser(long userId)
            => Ok(await _svc.GetByUserAsync(userId));

        [HttpGet("by-tenant/{tenantId:long}")]
        public async Task<ActionResult<IEnumerable<MembershipDto>>> GetByTenant(long tenantId)
            => Ok(await _svc.GetByTenantAsync(tenantId));

        [HttpPut("{membershipId:long}")]
        public async Task<ActionResult<MembershipDto>> Update(long membershipId, [FromBody] MembershipUpdateDto dto)
        {
            var updated = await _svc.UpdateAsync(membershipId, dto);
            return updated is null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{membershipId:long}")]
        public async Task<IActionResult> Delete(long membershipId)
        {
            var ok = await _svc.DeleteAsync(membershipId);
            return ok ? NoContent() : NotFound();
        }
    }
}
