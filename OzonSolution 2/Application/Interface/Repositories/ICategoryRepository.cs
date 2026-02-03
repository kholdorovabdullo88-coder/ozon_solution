using Ozon.Dtos;
using Ozon.Dtos.Requests;

namespace Ozon.Interface.Repositories
{
    public interface ICategoryRepository
    {
        Task<Guid> CreateAsync(CategoryRequestDto dto);
        Task<bool> UpdateAsync(Guid id, CategoryRequestDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<CategoryResponseDto> GetByIdAsync(Guid id);
        Task<IEnumerable<CategoryResponseDto>> GetAllAsync();
    }
}
