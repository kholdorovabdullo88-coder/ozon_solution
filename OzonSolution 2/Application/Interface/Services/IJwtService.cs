using Ozon.Models;

namespace Ozon.Interface.Services;

public interface IJwtService
{
    string GenerateToken(User user);
}