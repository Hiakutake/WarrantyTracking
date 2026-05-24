using Microsoft.AspNetCore.Mvc;
using Services.DTOs;
using Services.Interfaces;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WarrantiesController : ControllerBase
    {
        private readonly IWarrantyService _service;

        public WarrantiesController(IWarrantyService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WarrantyDto>>> GetAll([FromQuery] string? status)
        {
            if (!string.IsNullOrEmpty(status))
                return Ok(await _service.GetByStatusAsync(status));
            
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("expiring")]
        public async Task<ActionResult<IEnumerable<WarrantyDto>>> GetExpiring([FromQuery] int days = 30)
        {
            return Ok(await _service.GetExpiringSoonAsync(days));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<WarrantyDto>> GetById(int id)
        {
            var warranty = await _service.GetByIdAsync(id);
            return warranty == null ? NotFound() : Ok(warranty);
        }

        [HttpPost]
        public async Task<ActionResult<WarrantyDto>> Create([FromBody] CreateWarrantyDto dto)
        {
            var warranty = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = warranty.Id }, warranty);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<WarrantyDto>> Update(int id, [FromBody] UpdateWarrantyDto dto)
        {
            var warranty = await _service.UpdateAsync(id, dto);
            return Ok(warranty);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}