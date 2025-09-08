using Dex.api.Dto;
using Dex.api.Entities;
using Dex.api.Interfaces;
using Dex.api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Dex.api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductServices _service;

        public ProductsController(IProductServices service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            var product = await _service.GetByIdAsync(id);
            return product is null ? NotFound() : Ok(product);
        }

        [HttpPost]
        public async Task<ActionResult<Product>> Create(ProductDto dto)
        {
            var product = await _service.CreateAsync(dto.Name, dto.Description, dto.Image, dto.categoryIDs);
            return CreatedAtAction(nameof(GetById), new { id = product.ProductID }, product);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProductDto dto)
        {
            await _service.UpdateAsync(id, dto.Name, dto.Description, dto.Image, dto.categoryIDs);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
