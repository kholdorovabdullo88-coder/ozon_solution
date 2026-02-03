using Application.Interface.Repositories;
using Microsoft.EntityFrameworkCore;
using Ozon.Data;
using Ozon.Models;



    namespace Infrastructure.Repositories
    {
        public class OrderRepository : IOrderRepository
        {
            private readonly AppDbContext _context;

            public OrderRepository(AppDbContext context)
            {
                _context = context;
            }

            public IQueryable<Order> GetAllQuerableAsync()
            {
                return  _context.Orders.AsQueryable();
            }

            public async Task<Order?> GetByIdAsync(Guid id)
            {
                return await _context.Orders.FirstOrDefaultAsync(o => o.Id == id);
            }

            public async Task CreateAsync(Order order)
            {
                await _context.Orders.AddAsync(order);
                await _context.SaveChangesAsync();
            }

            public async Task UpdateAsync(Order order)
            {
                _context.Orders.Update(order);
                await _context.SaveChangesAsync();
            }

            public async Task<bool> DeleteAsync(Guid id)
            {
                var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id);
                if (order == null) return false;

                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
                return true;
            }
        }
    }




