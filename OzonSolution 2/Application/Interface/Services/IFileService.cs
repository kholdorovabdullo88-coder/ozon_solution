using Microsoft.AspNetCore.Http;
using Ozon.Services;

namespace Ozon.Interface.Services;

public interface IFileService
{
    Task RemoveAsync(string fileUrl);
    Task<FileDto> SaveAsync(IFormFile file);
}