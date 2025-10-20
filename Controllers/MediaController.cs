using GiaPha.Api.Dtos.Media;
using GiaPha.Api.Services.MediaSrv;
using Microsoft.AspNetCore.Mvc;

namespace GiaPha.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MediaController : ControllerBase
    {
        private readonly IMediaService _svc;
        public MediaController(IMediaService svc) => _svc = svc;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MediaDto>>> GetAll(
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
        public async Task<ActionResult<MediaDto>> GetById(long id)
        {
            var data = await _svc.GetByIdAsync(id);
            return data is null ? NotFound() : Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult<MediaDto>> Create([FromBody] MediaCreateDto dto)
        {
            try
            {
                var created = await _svc.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.mediaId }, created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("{id:long}")]
        public async Task<ActionResult<MediaDto>> Update(long id, [FromBody] MediaUpdateDto dto)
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

        // ===== Links =====
        [HttpPost("{mediaId:long}/links")]
        public async Task<ActionResult<MediaLinkDto>> AddLink(long mediaId, [FromBody] MediaLinkCreateDto body)
        {
            try
            {
                var created = await _svc.AddLinkAsync(body with { mediaId = mediaId });
                return CreatedAtAction(nameof(GetLinks), new { mediaId }, created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("{mediaId:long}/links")]
        public async Task<ActionResult<IEnumerable<MediaLinkDto>>> GetLinks(long mediaId)
        {
            var links = await _svc.GetLinksAsync(mediaId);
            return Ok(links);
        }

        [HttpDelete("links/{mediaLinkId:long}")]
        public async Task<IActionResult> RemoveLink(long mediaLinkId)
        {
            var ok = await _svc.RemoveLinkAsync(mediaLinkId);
            return ok ? NoContent() : NotFound();
        }
    }
}
