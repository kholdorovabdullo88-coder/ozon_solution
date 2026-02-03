using Application.Interface.Repositories;
using Microsoft.EntityFrameworkCore;
using Ozon.Data;
using Ozon.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class CartRepository(AppDbContext context) : ICartRepository
    {
        public async Task<Cart> CreateAsync(Cart cart)
        {
            await context.Carts.AddAsync(cart);
            await context.SaveChangesAsync();
            return  cart;
        }
        public async Task<Cart?> GetByIdAsync(Guid id)
        {
            return await context.Carts
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<Cart>> GetAllAsync(Guid userId)
        {
            return await context.Carts.Where(x=>x.UserId ==userId).ToListAsync();
        }

        public async Task AddAsync(Cart cart)
        {
            await context.Carts.AddAsync(cart);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Cart cart)
        {
            context.Carts.Update(cart);
            await context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var cart = await context.Carts.FirstOrDefaultAsync(c => c.Id == id);
            if (cart == null) return false;

            context.Carts.Remove(cart);
            await context.SaveChangesAsync();
            return true;
        }
    }
}

