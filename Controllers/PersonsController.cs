using GiaPha.Api.Dtos.Persons;
using GiaPha.Api.Services.Persons;
using Microsoft.AspNetCore.Mvc;

namespace GiaPha.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonsController : ControllerBase
    {
        private readonly IPersonService _svc;
        public PersonsController(IPersonService svc) => _svc = svc;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PersonDto>>> GetAll(
            [FromQuery] long tenantId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50,
            [FromQuery] string? q = null)
        {
            if (tenantId <= 0) return BadRequest("tenantId is required.");
            var data = await _svc.GetAllAsync(tenantId, page, pageSize, q);
            return Ok(data);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<PersonDto>> GetById(long id)
        {
            var data = await _svc.GetByIdAsync(id);
            return data is null ? NotFound() : Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult<PersonDto>> Create([FromBody] PersonCreateDto dto)
        {
            var created = await _svc.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.personId }, created);
        }

        [HttpPut("{id:long}")]
        public async Task<ActionResult<PersonDto>> Update(long id, [FromBody] PersonUpdateDto dto)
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
