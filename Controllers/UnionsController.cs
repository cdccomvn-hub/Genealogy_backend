using GiaPha.Api.Dtos.Unions;
using GiaPha.Api.Services.Unions;
using Microsoft.AspNetCore.Mvc;

namespace GiaPha.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UnionsController : ControllerBase
    {
        private readonly IUnionService _svc;
        public UnionsController(IUnionService svc) => _svc = svc;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UnionDto>>> GetAll(
            [FromQuery] long tenantId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50,
            [FromQuery] long? personId = null)
        {
            if (tenantId <= 0) return BadRequest("tenantId is required.");
            var data = await _svc.GetAllAsync(tenantId, page, pageSize, personId);
            return Ok(data);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<UnionDto>> GetById(long id)
        {
            var data = await _svc.GetByIdAsync(id);
            return data is null ? NotFound() : Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult<UnionDto>> Create([FromBody] UnionCreateDto dto)
        {
            var created = await _svc.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.unionId }, created);
        }

        [HttpPut("{id:long}")]
        public async Task<ActionResult<UnionDto>> Update(long id, [FromBody] UnionUpdateDto dto)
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
