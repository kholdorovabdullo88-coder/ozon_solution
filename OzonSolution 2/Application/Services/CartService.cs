using Application.Interface.Repositories;
using Application.Interface.Services;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Ozon.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
   
        public class CartService : ICartService
        {
            private readonly ICartRepository _cartRepository;

            public CartService(ICartRepository cartRepository)
            {
                _cartRepository = cartRepository;
            }

            public async Task<Guid> CreateAsync(Cart cart)
            {
                await _cartRepository.AddAsync(cart);
                return cart.Id;
            }

            public async Task<Cart?> GetByIdAsync(Guid id)
            {
                return await _cartRepository.GetByIdAsync(id);
            }

            public async Task<IEnumerable<Cart>> GetAllAsync(Guid userId)
            {
                return await _cartRepository.GetAllAsync(userId);
            }

            public async Task<Cart?> UpdateAsync(Cart cart)
            {
                var cartUpdate = await _cartRepository.GetByIdAsync(cart.Id);
                if (cartUpdate is null) throw new Exception("Такой карты не существует");
                await _cartRepository.UpdateAsync(cart);
                return cart;
            }

            public async Task<bool> DeleteAsync(Guid id)
            {
                return await _cartRepository.DeleteAsync(id);
            }

        }
}

