using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ozon.Dtos.Requests;
using Ozon.Interface.Services;

namespace Ozon.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class AdminCategoryController(ICategoryService service) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CategoryRequestDto dto)
        {
            var id = await service.CreateAsync(dto);
            return Ok(new { Id = id });
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CategoryRequestDto dto)
        {
            var result = await service.UpdateAsync(id, dto);
            if (!result) return NotFound();
            return Ok("");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {

            var result = await service.DeleteAsync(id);
            if (!result) return NotFound();
            return Ok("");
        }
    }
}
