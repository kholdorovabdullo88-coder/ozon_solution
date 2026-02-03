using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ozon.Dtos.Requests;
using Ozon.Interface.Services;

namespace Ozon.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController(ICategoryService service) : ControllerBase
    {
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var category = await service.GetByIdAsync(id);
            if (category == null) return NotFound();
            return Ok(category);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await service.GetAllAsync();
            return Ok(categories);
        }
    }
}
