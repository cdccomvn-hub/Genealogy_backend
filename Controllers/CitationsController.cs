using GiaPha.Api.Dtos.Sources;
using GiaPha.Api.Services.Sources;
using Microsoft.AspNetCore.Mvc;

namespace GiaPha.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CitationsController : ControllerBase
    {
        private readonly ICitationService _svc;
        public CitationsController(ICitationService svc) => _svc = svc;

        [HttpGet("by-source/{sourceId:long}")]
        public async Task<ActionResult<IEnumerable<CitationDto>>> GetBySource(long sourceId)
            => Ok(await _svc.GetBySourceAsync(sourceId));

        [HttpGet("by-target")]
        public async Task<ActionResult<IEnumerable<CitationDto>>> GetByTarget(
            [FromQuery] string citedTable, [FromQuery] long citedId)
            => Ok(await _svc.GetByTargetAsync(citedTable, citedId));

        [HttpPost]
        public async Task<ActionResult<CitationDto>> Create([FromBody] CitationCreateDto dto)
        {
            try
            {
                var created = await _svc.CreateAsync(dto);
                return CreatedAtAction(nameof(GetBySource), new { sourceId = created.sourceId }, created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("{citationId:long}")]
        public async Task<IActionResult> Delete(long citationId)
        {
            var ok = await _svc.DeleteAsync(citationId);
            return ok ? NoContent() : NotFound();
        }
    }
}
