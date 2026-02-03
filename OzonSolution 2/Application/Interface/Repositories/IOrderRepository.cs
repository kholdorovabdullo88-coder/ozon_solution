using Microsoft.AspNetCore.Http;
using Ozon.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interface.Repositories
{
    public interface IOrderRepository
    {
        
            IQueryable<Order> GetAllQuerableAsync();
            Task<Order?> GetByIdAsync(Guid id);
            Task CreateAsync(Order order);
            Task UpdateAsync(Order order);
            Task<bool> DeleteAsync(Guid id);
        }
    }
