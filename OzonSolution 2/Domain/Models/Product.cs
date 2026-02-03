namespace Ozon.Models
{
    public class Product: BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public Guid CategoryId { get; set; }   
        public string CategoryName { get; set; }
        public List<DataFile> Images { get; set; }

       
    }
}
