using Application.Interface.Services;
using Microsoft.AspNetCore.Mvc;
using Ozon.Controllers;
using Ozon.Models;


        [ApiController]
        [Route("api/[controller]")]
        public class CartController : ApiBaseController
        {
            private readonly ICartService _cartService;

            public CartController(ICartService cartService)
            {
                _cartService = cartService;
            }

            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                var carts = await _cartService.GetAllAsync(UserId);
                return Ok(carts);
            }

            [HttpGet("{id}")]
            public async Task<IActionResult> GetById(Guid id)
            {
                var cart = await _cartService.GetByIdAsync(id);
                if (cart == null) return NotFound();
                return Ok(cart);
            }

            [HttpPost]
            public async Task<IActionResult> Create([FromBody] Cart cart)
            {
                cart.UserId = UserId;
                var newCart = await _cartService.CreateAsync(cart);
                return Ok(newCart);
            }

            [HttpPut("{id}")]
            public async Task<IActionResult> Update(Guid id, [FromBody] Cart cart)
            {
                cart.Id = id;
                var updated = await _cartService.UpdateAsync(cart);
                if (updated == null) return NotFound();
                return Ok(updated);
            }

            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(Guid id)
            {
                var deleted = await _cartService.DeleteAsync(id);
                if (!deleted) return NotFound();
                return NoContent();
            }
        }
