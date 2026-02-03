using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ozon.Enums;
using Ozon.Models;

namespace Ozon.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(b => b.Id);
            builder.Property(b => b.Email).IsRequired().HasMaxLength(200);
            // Добавляем админа
            builder.HasData(new User
            {
                FirstName = "Admin",
                LastName = "Admin",
                Email = "admin@shop.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"), // Хешируем пароль
                Role = UserRole.Admin
            });
        }
    }
}
