using Microsoft.AspNetCore.Http;

namespace Ozon.Dtos.Requests;

public record struct UserProfileRequestDto(int UserId, IFormFile File);