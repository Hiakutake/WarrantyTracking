using Microsoft.AspNetCore.Mvc;
using Services.DTOs;
using Services.Interfaces;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ManufacturersController : ControllerBase
    {
        private readonly IManufacturerService _service;

        public ManufacturersController(IManufacturerService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ManufacturerDto>>> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ManufacturerDto>> GetById(int id)
        {
            var manufacturer = await _service.GetByIdAsync(id);
            return manufacturer == null ? NotFound() : Ok(manufacturer);
        }

        [HttpPost]
        public async Task<ActionResult<ManufacturerDto>> Create([FromBody] CreateManufacturerDto dto)
        {
            var manufacturer = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = manufacturer.Id }, manufacturer);
        }
    }
}