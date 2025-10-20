using GiaPha.Api.Dtos.Sources;
using GiaPha.Api.Services.Sources;
using Microsoft.AspNetCore.Mvc;

namespace GiaPha.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SourcesController : ControllerBase
    {
        private readonly ISourceService _svc;
        public SourcesController(ISourceService svc) => _svc = svc;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SourceDto>>> GetAll(
            [FromQuery] long tenantId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 100,
            [FromQuery] string? q = null)
        {
            if (tenantId <= 0) return BadRequest("tenantId is required.");
            var data = await _svc.GetAllAsync(tenantId, page, pageSize, q);
            return Ok(data);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<SourceDto>> GetById(long id)
        {
            var data = await _svc.GetByIdAsync(id);
            return data is null ? NotFound() : Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult<SourceDto>> Create([FromBody] SourceCreateDto dto)
        {
            try
            {
                var created = await _svc.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.sourceId }, created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("{id:long}")]
        public async Task<ActionResult<SourceDto>> Update(long id, [FromBody] SourceUpdateDto dto)
        {
            try
            {
                var updated = await _svc.UpdateAsync(id, dto);
                return updated is null ? NotFound() : Ok(updated);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id)
        {
            var ok = await _svc.DeleteAsync(id);
            return ok ? NoContent() : NotFound();
        }
    }
}
