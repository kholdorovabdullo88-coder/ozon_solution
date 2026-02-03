using Ozon.Dtos.Requests;
using Ozon.Dtos.Responses;
using Ozon.Interface.Repositories;
using Ozon.Interface.Services;
using Ozon.Models;

namespace Ozon.Services
{
    public class ProductService(IProductRepository productRepository, IFileService fileService)
        : IProductService
    {
        public async Task<Guid> CreateAsync(ProductRequestDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Description = dto.Description,
                CategoryId = dto.CategoryId
            };
            if (dto.Image.Count > 0)
            {
                foreach(var file in dto.Image)
                {
                    var imagePath = await fileService.SaveAsync(file);
                    product.Images.Add(new DataFile
                    {
                        Extension = imagePath.Extension,
                        Path = imagePath.Url,
                        ProductId = product.Id,
                        Name = imagePath.Name,
                        Size = imagePath.Size
                    });
                }
               
            }
          
            await productRepository.CreateAsync(product);
            return product.Id;
        }

        public async Task DeleteAsync(Guid id)
        {
            var product = await productRepository.GetByIdAsync(id);
            if (product == null)
                throw new KeyNotFoundException("");
            await productRepository.DeleteAsync(product);
        }

        public async Task<List<ProductResponseDto>> GetAllAsync()
        {
            var product = await productRepository.GetAllAsync();
            var result = product.Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Description = p.Description,
                CategoryId = p.CategoryId
            }).ToList();

            return result;
        }

        public async Task<ProductResponseDto?> GetByIdAsync(Guid id)
        {
            var product = await productRepository.GetByIdAsync(id);
            if (product == null)
                throw new KeyNotFoundException("");
            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Description = product.Description,
                CategoryId = product.CategoryId
            };
        }

        public async Task UpdateAsync(Guid id, ProductRequestDto dto)
        {
            var product = await productRepository.GetByIdAsync(id);
            if (product == null)
                throw new KeyNotFoundException("");

            product.Name = dto.Name;
            product.Price = dto.Price;
            product.Description = dto.Description;
            product.CategoryId = dto.CategoryId;

            await productRepository.UpdateAsync(product);
            
        }
    }
}
