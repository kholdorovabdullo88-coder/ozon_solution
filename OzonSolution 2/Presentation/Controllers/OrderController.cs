using Application.Dtos.Requests;
using Application.Dtos.Responses;
using Application.Interface.Services;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ozon.Controllers;
using Ozon.Enums;
using System.Net.WebSockets;


namespace Presentation.Controllers
    {
        [ApiController]
        [Route("api/[controller]")]
        public class OrderController(IOrderService orderService) : ApiBaseController
        {
            private readonly IOrderService _orderService = orderService;


            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                return Ok(await orderService.GetAllAsync(UserId));
            }

            [HttpGet("{id}")]
            public async Task<IActionResult> GetById(Guid id)
            {
                var order = await orderService.GetByIdAsync(id);
                if (order == null)
                    return NotFound();

                return Ok(order);
            }

       
            [HttpPost]
            public async Task<IActionResult> Create([FromBody] OrderRequestDto dto)
            {
                var createdId = await _orderService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = createdId }, null);
            }

            [HttpPut("{id}")]
            public async Task<IActionResult> Update(Guid id, [FromBody] OrderRequestDto dto)
            {
                var updated = await _orderService.UpdateAsync(id, dto);
                if (updated == null)
                    return NotFound();

                return Ok(updated);
            }

            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(Guid id)
            {
                var deleted = await _orderService.DeleteAsync(id);
                if (!deleted)
                    return NotFound();

                return NoContent();
            }

        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateOrderStatusRequestDto dto)
        {
            var result = await _orderService.UpdateStatusAsync(id, dto);
            if (result == null) return NotFound("");

            return Ok(result);
        }
        }
    }
