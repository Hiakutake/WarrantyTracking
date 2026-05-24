using Microsoft.AspNetCore.Mvc;
using Services.DTOs;
using Services.Interfaces;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PurchasesController : ControllerBase
    {
        private readonly IPurchaseService _service;

        public PurchasesController(IPurchaseService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PurchaseDto>>> GetAll([FromQuery] int? customerId)
        {
            if (customerId.HasValue)
                return Ok(await _service.GetByCustomerIdAsync(customerId.Value));
            
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<PurchaseDto>> GetById(int id)
        {
            var purchase = await _service.GetByIdAsync(id);
            return purchase == null ? NotFound() : Ok(purchase);
        }

        [HttpPost]
        public async Task<ActionResult<PurchaseDto>> Create([FromBody] CreatePurchaseDto dto)
        {
            var purchase = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = purchase.Id }, purchase);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}