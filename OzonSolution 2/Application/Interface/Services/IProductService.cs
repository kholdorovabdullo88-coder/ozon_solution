using Ozon.Dtos.Requests;
using Ozon.Dtos.Responses;

namespace Ozon.Interface.Services
{
    public interface IProductService
    {
        Task<Guid> CreateAsync(ProductRequestDto dto);
        Task UpdateAsync(Guid id, ProductRequestDto dto);
        Task DeleteAsync(Guid id);
        Task<List<ProductResponseDto>> GetAllAsync();
        Task<ProductResponseDto?> GetByIdAsync(Guid id);
    }
}
