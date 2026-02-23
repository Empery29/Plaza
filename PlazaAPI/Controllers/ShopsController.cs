using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PlazaAPI.DTO;
using PlazaAPI.Services;

namespace PlazaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopsController : ControllerBase
    {
        private readonly IShopServices _services;
        public ShopsController(IShopServices services)
        {
            _services = services;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllShopAsync()
        {
            var shop = await _services.GetAllAsync();
            return Ok(shop);
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var shop = await _services.GetByIdAsync(id);
            if(shop == null)
            {
                return NotFound();
            }
            return Ok(shop);
        }

        [HttpPost]
        public async Task<IActionResult> CreateShopAsync(CreateShopDto model)
        {
            var shop = await _services.CreateAsync(model);
            if (shop == null) return null;
                return Ok(shop);
        }

        [HttpPatch]
        public async Task<IActionResult> UpdateShopAsync([FromQuery] int id, [FromBody] UpdateShopDto model)
        {
            var shop = await _services.UpdateAsync(id, model);
            return Ok(shop);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteShopAsync(int id)
        {
            await _services.DeleteAsync(id);
            return NoContent();
        }
    }
}
