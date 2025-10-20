using GiaPha.Api.Dtos.Relations;
using GiaPha.Api.Services.Relations;
using Microsoft.AspNetCore.Mvc;

namespace GiaPha.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParentChildController : ControllerBase
    {
        private readonly IParentChildService _svc;
        public ParentChildController(IParentChildService svc) => _svc = svc;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ParentChildDto>>> GetAll(
            [FromQuery] long tenantId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 100,
            [FromQuery] long? parentId = null,
            [FromQuery] long? childId = null)
        {
            if (tenantId <= 0) return BadRequest("tenantId is required.");
            var data = await _svc.GetAllAsync(tenantId, page, pageSize, parentId, childId);
            return Ok(data);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<ParentChildDto>> GetById(long id)
        {
            var data = await _svc.GetByIdAsync(id);
            return data is null ? NotFound() : Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult<ParentChildDto>> Create([FromBody] ParentChildCreateDto dto)
        {
            try
            {
                var created = await _svc.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.linkId }, created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("{id:long}")]
        public async Task<ActionResult<ParentChildDto>> Update(long id, [FromBody] ParentChildUpdateDto dto)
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
