using GiaPha.Api.Dtos.Events;
using GiaPha.Api.Services.Events;
using Microsoft.AspNetCore.Mvc;

namespace GiaPha.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _svc;
        public EventsController(IEventService svc) => _svc = svc;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventDto>>> GetAll(
            [FromQuery] long tenantId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 100,
            [FromQuery] int? eventTypeId = null,
            [FromQuery] DateOnly? from = null,
            [FromQuery] DateOnly? to = null,
            [FromQuery] long? personId = null,
            [FromQuery] long? unionId = null)
        {
            if (tenantId <= 0) return BadRequest("tenantId is required.");
            var data = await _svc.GetAllAsync(tenantId, page, pageSize, eventTypeId, from, to, personId, unionId);
            return Ok(data);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<EventDto>> GetById(long id)
        {
            var data = await _svc.GetByIdAsync(id);
            return data is null ? NotFound() : Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult<EventDto>> Create([FromBody] EventCreateDto dto)
        {
            try
            {
                var created = await _svc.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.eventId }, created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("{id:long}")]
        public async Task<ActionResult<EventDto>> Update(long id, [FromBody] EventUpdateDto dto)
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
        [HttpPost("{eventId:long}/links")]
        public async Task<ActionResult<EventLinkDto>> AddLink(long eventId, [FromBody] EventLinkCreateDto body)
        {
            try
            {
                var created = await _svc.AddLinkAsync(body with { eventId = eventId });
                return CreatedAtAction(nameof(GetLinks), new { eventId }, created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("{eventId:long}/links")]
        public async Task<ActionResult<IEnumerable<EventLinkDto>>> GetLinks(long eventId)
        {
            var links = await _svc.GetLinksAsync(eventId);
            return Ok(links);
        }

        [HttpDelete("links/{eventLinkId:long}")]
        public async Task<IActionResult> RemoveLink(long eventLinkId)
        {
            var ok = await _svc.RemoveLinkAsync(eventLinkId);
            return ok ? NoContent() : NotFound();
        }
    }
}
