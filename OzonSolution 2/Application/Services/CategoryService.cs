using Ozon.Dtos;
using Ozon.Dtos.Requests;
using Ozon.Interface.Repositories;
using Ozon.Interface.Services;

namespace Ozon.Services
{
    public class CategoryService(ICategoryRepository repository) : ICategoryService
    {
        public async Task<Guid> CreateAsync(CategoryRequestDto dto)
        {
            return await repository.CreateAsync(dto);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {

            return await repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<CategoryResponseDto>> GetAllAsync()
        {
            return await repository.GetAllAsync();
        }

        public async Task<CategoryResponseDto> GetByIdAsync(Guid id)
        {
            return await repository.GetByIdAsync(id);
        }

        public async Task<bool> UpdateAsync(Guid id, CategoryRequestDto dto)
        {
            return await repository.UpdateAsync(id, dto);
        }
    }
}
