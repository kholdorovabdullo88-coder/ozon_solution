using Ozon.Interface.Repositories;
using Ozon.Models;
using Ozon.Enums;
using Ozon.Interface.Services;
using BCrypt.Net;

namespace Ozon.Services
{
    public class AuthService : IAuthServices
    {
        private readonly IUserRepository userRepository; // 
        private readonly IJwtService jwtService;

        public AuthService(IUserRepository userRepository, IJwtService jwtService)
        {
            this.userRepository = userRepository;
            this.jwtService = jwtService;
        }


        public async Task<string?> AuthenticateAsync(LoginDto dto)
        {
            var user = await userRepository.GetByUsernameAsync(dto.Username);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return null;

            return jwtService.GenerateToken(user);
        }

        public async Task<bool> RegisterAsync(string email, string password, UserRole role, string? firstName, string? lastName)
        {
            if (await userRepository.ExistsAsync(email))
                return false;

            var user = new User
            {
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = role
            };

            await userRepository.AddAsync(user);
            return true;
        }
    }
}
