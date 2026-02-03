namespace Ozon.Models
{
    public class Orderltem
    {
        public Guid OrderId { get; set; }
        public string Order { get; set; }
        public string Product { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
