using Application.Dtos.Requests;
using Application.Dtos.Responses;
namespace Application.Interface.Services
{
    public interface IOrderService
    {

        Task<List<OrderResponseDto>> GetAllAsync(Guid userId);
        Task<List<OrderResponseDto>> GetAllAsync();
        Task<OrderResponseDto?> GetByIdAsync(Guid id);
        Task<Guid> CreateAsync(OrderRequestDto dto);
        Task<OrderResponseDto?> UpdateAsync(Guid id, OrderRequestDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<OrderResponseDto?> UpdateStatusAsync(Guid id, UpdateOrderStatusRequestDto dto);
   }
}

