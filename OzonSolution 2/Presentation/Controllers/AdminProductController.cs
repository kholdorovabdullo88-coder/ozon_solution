using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ozon.Dtos.Requests;
using Ozon.Interface.Services;

namespace Ozon.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminProductController(IProductService productService) : ControllerBase
    {
        
        
        [HttpPost("products")]
        public async Task<IActionResult> CreateProduct([FromBody] ProductRequestDto dto)
        {
            var id = await productService.CreateAsync(dto);
            return CreatedAtAction(nameof(CreateProduct), new { id = id }, id);
        }

       
        [HttpPut("products/{id}")]
        public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] ProductRequestDto dto)
        {
            await productService.UpdateAsync(id, dto);

            return Ok(id);
        }

     
        [HttpDelete("products/{id}")]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            await productService.DeleteAsync(id);
            return NoContent();
        }
    }
    
}

