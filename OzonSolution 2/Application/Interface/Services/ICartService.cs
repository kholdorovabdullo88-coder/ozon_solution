using Ozon.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Services
{
    public interface ICartService
    {
        Task<Guid> CreateAsync(Cart cart);
        Task<bool> DeleteAsync(Guid id);
        Task<Cart?> UpdateAsync(Cart cart);
        Task<IEnumerable<Cart>> GetAllAsync(Guid userId);
        Task<Cart?> GetByIdAsync(Guid id);
        
    }
}
