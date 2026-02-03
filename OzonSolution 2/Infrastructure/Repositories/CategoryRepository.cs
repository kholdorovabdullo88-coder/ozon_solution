
using Ozon.Dtos;
using Ozon.Dtos.Requests;
using Ozon.Interface.Repositories;
using System.Security.Cryptography.X509Certificates;
using Microsoft.EntityFrameworkCore;
using Ozon.Data;
using Ozon.Models;

namespace Ozon.Repositories
{
    public class CategoryRepository(AppDbContext context) : ICategoryRepository
    {
        public async Task<Guid> CreateAsync(CategoryRequestDto dto)
        {
            var category = new Category
            {
                Name = dto.Name
            };
            await context.Categories.AddAsync(category);
            await context.SaveChangesAsync();
            return category.Id;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var category = await context.Categories.FirstOrDefaultAsync(category => category.Id == id);
            if (category == null) return false;
            context.Categories.Remove(category);
            await context.SaveChangesAsync();
            return await Task.FromResult(true);
        }

        public async Task<IEnumerable<CategoryResponseDto>> GetAllAsync()
        {
            var categories = await context.Categories.ToListAsync();
            return categories.Select(category => new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name
            });
        }


        public async Task<CategoryResponseDto> GetByIdAsync(Guid id)
        {
            var category = await context.Categories.FirstOrDefaultAsync(category => category.Id == id);
            if (category == null) return new CategoryResponseDto();
            return new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name
            };
        }

        public async Task<bool> UpdateAsync(Guid id, CategoryRequestDto dto)
        {
            var category =await context.Categories
                .FirstOrDefaultAsync(category => category.Id == id);
            if (category == null) return false;
            category.Name = dto.Name;
            return true;
        }
    }
}
