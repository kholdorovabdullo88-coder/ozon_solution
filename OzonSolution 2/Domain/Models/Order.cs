using Ozon.Enums;

namespace Ozon.Models
{
    public class Order: BaseEntity
    {
        public Guid  UserId { get; set; }
        public string User { get; set; }
        public OrderStatus statuc { get; set; } 
        public string DeliveryAddress { get; set; }
        public string PaymentMethod { get; set; }
        public string ImagePath { get; set; }
        public OrderStatus Status { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CustomerName { get; set; }
      
    }
}
