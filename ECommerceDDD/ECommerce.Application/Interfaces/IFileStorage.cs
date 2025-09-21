
using Microsoft.AspNetCore.Http;

namespace ECommerce.Application.Interfaces
{
    public interface IFileStorage
    {
        Task<string> SaveAsync(IFormFile file, CancellationToken ct);
        Task<string> SaveBase64Async(string base64, string fileNameHint, CancellationToken ct);
    }
}
