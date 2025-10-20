using GiaPha.Api.Dtos.Tenants;
using GiaPha.Api.Services.Tenants;
using Microsoft.AspNetCore.Mvc;

namespace GiaPha.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TenantsController : ControllerBase
    {
        private readonly ITenantService _svc;
        public TenantsController(ITenantService svc) => _svc = svc;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TenantDto>>> GetAll([FromQuery]int page = 1, [FromQuery]int pageSize = 50, [FromQuery]string? q = null)
            => Ok(await _svc.GetAllAsync(page, pageSize, q));

        [HttpGet("{id:long}")]
        public async Task<ActionResult<TenantDto>> GetById(long id)
        {
            var data = await _svc.GetByIdAsync(id);
            return data is null ? NotFound() : Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult<TenantDto>> Create([FromBody] TenantCreateDto dto)
        {
            var created = await _svc.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.TenantId }, created);
        }

        [HttpPut("{id:long}")]
        public async Task<ActionResult<TenantDto>> Update(long id, [FromBody] TenantUpdateDto dto)
        {
            var updated = await _svc.UpdateAsync(id, dto);
            return updated is null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id)
        {
            var ok = await _svc.DeleteAsync(id);
            return ok ? NoContent() : NotFound();
        }
    }
}
