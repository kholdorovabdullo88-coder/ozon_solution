namespace Ozon.Models
{
    public class DataFile: BaseEntity
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public string Extension { get; set; }
        public long Size { get; set; }
        public Guid ProductId { get; set; }
    }
}