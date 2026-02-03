namespace Ozon.Models
{
    public class Category: BaseEntity
    {
        public string Name { get; set; }
        public Category ParentCategory { get; set; }
        public Guid? ParentCategoryId { get; set; } // FK -> Categories (self-referencing)

        public ICollection<Category> Subcategories { get; set; } = new List<Category>();
    }
}
