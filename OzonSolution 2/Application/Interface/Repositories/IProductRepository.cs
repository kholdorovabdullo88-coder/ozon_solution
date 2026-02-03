using Ozon.Models;

namespace Ozon.Interface.Repositories
{
    public interface IProductRepository
    {
        Task<Guid> CreateAsync(Product product);
        Task<Product> GetByIdAsync(Guid id);
        Task<List<Product>> GetAllAsync();
        Task UpdateAsync(Product product);
        Task DeleteAsync(Product product);
    }
}
