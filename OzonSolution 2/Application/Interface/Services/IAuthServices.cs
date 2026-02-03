using Ozon.Enums;
using Ozon.Models;
using Ozon.Services;

namespace Ozon.Interface.Services
{
    public interface IAuthServices
    {
        Task<bool> RegisterAsync(string email, string password,
            UserRole role, string? firstName,
            string? lastName);

        Task<string?> AuthenticateAsync(LoginDto dto);
    }
}
