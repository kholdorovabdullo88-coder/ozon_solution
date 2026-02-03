using Microsoft.EntityFrameworkCore;
using Ozon.Data;
using Ozon.Interface.Repositories;
using Ozon.Models;

namespace Ozon.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext context;
        public async Task<Guid> CreateAsync(Product product)
        {
            context.Products.Add(product);
            await context.SaveChangesAsync();
            return product.Id;
        }

        public async Task DeleteAsync(Product product)
        {
            context.Products.Remove(product);
            await context.SaveChangesAsync();

        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await context.Products.ToListAsync();
        }

        public async Task<Product> GetByIdAsync(Guid id)
        {
            return await context.Products.FindAsync(id);
        }

        public async Task UpdateAsync(Product product)
        {
            context.Products.Update(product);
            await context.SaveChangesAsync();
        }

       
    }
}
