namespace Ozon.Models
{
    public class Cart: BaseEntity
    {
        public Guid UserId { get; set; }
        public List<Cartltem> ltem { get; set; }
    }
}
