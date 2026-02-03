namespace Ozon.Dtos.Responses
{
    public class ProductResponseDto
    {
        public string Name { get; set; }
        public Guid Id { get; set; }
        public Guid CategoryId { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImagePath { get; set; }

    }
}
