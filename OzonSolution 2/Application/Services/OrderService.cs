using Application.Dtos.Requests;
using Application.Dtos.Responses;
using Application.Interface.Repositories;
using Application.Interface.Services;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Ozon.Models;


public class OrderService(IOrderRepository orderRepository) : IOrderService
{

    public async Task<List<OrderResponseDto>> GetAllAsync(Guid userId)
    {
        var query = orderRepository.GetAllQuerableAsync();
        query = query.Where(x => x.UserId == userId);
        return await query.Select(o => new OrderResponseDto
        {
            Id = o.Id,
            CustomerName = (string)o.CustomerName,
            TotalPrice = (decimal)o.TotalPrice
        }).ToListAsync();
    }

    public async Task<List<OrderResponseDto>> GetAllAsync()
    {
        var query = orderRepository.GetAllQuerableAsync();
        return await query.Select(o => new OrderResponseDto
        {
            Id = o.Id,
            CustomerName = (string)o.CustomerName,
            TotalPrice = (decimal)o.TotalPrice
        }).ToListAsync();
    }

    public async Task<OrderResponseDto?> GetByIdAsync(Guid id)
    {
        var order = await orderRepository.GetByIdAsync(id);
        if (order == null) return null;

        return new OrderResponseDto
        {
            Id = order.Id,
            CustomerName = (string)order.CustomerName,
            TotalPrice = (decimal)order.TotalPrice
        };
    }

    public async Task<Guid> CreateAsync(OrderRequestDto dto)
    {
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerName = dto.CustomerName,
            TotalPrice = dto.TotalPrice
        };

        await orderRepository.CreateAsync(order);
        return order.Id;
    }

    public async Task<OrderResponseDto?> UpdateAsync(Guid id, OrderRequestDto dto)
    {
        var order = await orderRepository.GetByIdAsync(id);
        if (order == null) return null;

        order.CustomerName = dto.CustomerName;
        order.TotalPrice = dto.TotalPrice;

        await orderRepository.UpdateAsync(order);

        return new OrderResponseDto
        {
            Id = order.Id,
            CustomerName = (string)order.CustomerName,
            TotalPrice = (decimal)order.TotalPrice
        };
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var order = await orderRepository.GetByIdAsync(id);
        if (order == null)
            return false;
        await orderRepository.DeleteAsync(id);
        return true;
    }

    public async Task<OrderResponseDto?> UpdateStatusAsync(Guid id, UpdateOrderStatusRequestDto dto)
    {
        var order = await orderRepository.GetByIdAsync(id);
        if (order == null) return null;

        order.Status = dto.Status;
         await orderRepository.UpdateAsync(order);

        return order.Adapt<OrderResponseDto>();
    }

}           


