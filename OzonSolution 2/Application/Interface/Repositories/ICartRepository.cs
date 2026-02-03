using Ozon.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Repositories
{
    public interface ICartRepository
    {
        Task<Cart> CreateAsync(Cart cart);
        Task<Cart> GetByIdAsync(Guid id);
        Task<List<Cart>> GetAllAsync(Guid userId);
        Task UpdateAsync(Cart cart);
        Task<bool> DeleteAsync(Guid id);
        Task AddAsync(Cart cart);
    }
}
