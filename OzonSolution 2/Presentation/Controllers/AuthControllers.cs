using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Ozon.Dtos.Requests;
using Ozon.Dtos.Responses;
using Ozon.Enums;
using Ozon.Interface.Services;
using Ozon.Models;
using Ozon.Services;

namespace Ozon.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthControllers : ControllerBase
    {
        private readonly IAuthServices _authService;

        public AuthControllers(IAuthServices authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto request)
        {
            var token = await _authService.AuthenticateAsync(request);
            if (token == null)
                return Unauthorized();

            return Ok(new ApiResponse<string>(token, "Успешняя авторизация"));
        }

        [HttpPost("register/user")]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterRequestDto request)
        {
            var success = await _authService.RegisterAsync(request.Email, 
                request.Password, 
                UserRole.User, 
                request.FirstName,
                request.LastName);
            if (!success)
                return BadRequest(new ApiResponse<string>("Пользователь с таким именем уже существует"));

            return Ok(new ApiResponse<bool>(success,"Регистрация успешна"));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("register/admin")]
        public async Task<IActionResult> RegisterAdmin([FromBody] RegisterRequestDto request)
        {
            var success = await _authService.RegisterAsync(request.Email, 
                request.Password, 
                UserRole.Admin, 
                request.FirstName, 
                request.LastName);
            if (!success)
                return BadRequest(new ApiResponse<string>("Ошибка при регистрации администратора"));

            return Ok(new ApiResponse<bool>(success, "Администратор успешно зарегистрирован"));
        }
    }
}
