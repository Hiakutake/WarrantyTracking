using Microsoft.AspNetCore.Mvc;
using Services.DTOs;
using Services.Interfaces;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StoresController : ControllerBase
    {
        private readonly IStoreService _service;

        public StoresController(IStoreService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<StoreDto>>> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<StoreDto>> GetById(int id)
        {
            var store = await _service.GetByIdAsync(id);
            return store == null ? NotFound() : Ok(store);
        }

        [HttpPost]
        public async Task<ActionResult<StoreDto>> Create([FromBody] CreateStoreDto dto)
        {
            var store = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = store.Id }, store);
        }
    }
}