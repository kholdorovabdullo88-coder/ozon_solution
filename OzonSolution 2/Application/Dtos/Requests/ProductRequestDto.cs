using Microsoft.AspNetCore.Http;
using System.Security.Cryptography.X509Certificates;

namespace Ozon.Dtos.Requests
{
    public class ProductRequestDto
    {
        public string Name { get; set; } = null;
        public string Description { get; set; } = null;
        public decimal Price { get; set; } 
        public List<IFormFile> Image { get; set; }
        public Guid CategoryId { get; internal set; }
        public Guid Id { get; internal set; }
    }
}
