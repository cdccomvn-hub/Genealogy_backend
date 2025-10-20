using GiaPha.Api.Dtos.Places;
using GiaPha.Api.Services.Places;
using Microsoft.AspNetCore.Mvc;

namespace GiaPha.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlacesController : ControllerBase
    {
        private readonly IPlaceService _svc;
        public PlacesController(IPlaceService svc) => _svc = svc;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PlaceDto>>> GetAll(
            [FromQuery] long? tenantId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 100,
            [FromQuery] long? parentId = null,
            [FromQuery] string? q = null)
        {
            var data = await _svc.GetAllAsync(tenantId, page, pageSize, parentId, q);
            return Ok(data);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<PlaceDto>> GetById(long id)
        {
            var data = await _svc.GetByIdAsync(id);
            return data is null ? NotFound() : Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult<PlaceDto>> Create([FromBody] PlaceCreateDto dto)
        {
            try
            {
                var created = await _svc.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.placeId }, created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("{id:long}")]
        public async Task<ActionResult<PlaceDto>> Update(long id, [FromBody] PlaceUpdateDto dto)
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
            try
            {
                var ok = await _svc.DeleteAsync(id);
                return ok ? NoContent() : NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { error = ex.Message });
            }
        }
    }
}
