using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ozon.Models;

namespace Ozon.Configurations
{
    public class CartConfiguration : IEntityTypeConfiguration<Cart>
    {
  
        public void Configure(EntityTypeBuilder<Cart> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.UserId).HasMaxLength(200);
        }
     } 
}