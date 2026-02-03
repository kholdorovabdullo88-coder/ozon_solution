using Ozon.Dtos;
using Ozon.Dtos.Requests;

namespace Ozon.Interface.Services
{
    public interface ICategoryService
    {
        Task<Guid> CreateAsync(CategoryRequestDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<CategoryResponseDto> GetByIdAsync(Guid id);
        Task<IEnumerable<CategoryResponseDto>> GetAllAsync();
        Task<bool> UpdateAsync(Guid id, CategoryRequestDto dto);
    }
}
