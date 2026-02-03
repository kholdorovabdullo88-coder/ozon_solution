using Microsoft.AspNetCore.Mvc;
using Ozon.Interface.Services;

namespace Presentation.Controllers
{
        [ApiController]
        [Route("api/[controller]")]
        public class ProductController(IProductService productService) : ControllerBase
        {

            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                 var products = await productService.GetAllAsync();
                return Ok(products);
            }

            
            [HttpGet("{id}")]
            public async Task<IActionResult> GetById(Guid id)
            {
                var product = await productService.GetByIdAsync(id);

                if (product == null)
                    return NotFound();

                return Ok(product);
            }
        }
    }

