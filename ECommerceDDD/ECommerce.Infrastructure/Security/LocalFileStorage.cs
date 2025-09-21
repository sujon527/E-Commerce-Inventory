
using System.Text.RegularExpressions;

using ECommerce.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace ECommerce.Infrastructure.Security
{
    public class LocalFileStorage : IFileStorage
    {
        private readonly IWebHostEnvironment _env;
        private static readonly Regex _base64Header = new("^data:image\\/(png|jpg|jpeg);base64,", RegexOptions.IgnoreCase);


        public LocalFileStorage(IWebHostEnvironment env) => _env = env;


        public async Task<string> SaveAsync(IFormFile file, CancellationToken ct)
        {
            Directory.CreateDirectory(Path.Combine(_env.WebRootPath ?? "wwwroot", "images"));
            var fileName = $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName)}";
            var rel = Path.Combine("images", fileName).Replace("\\", "/");
            var abs = Path.Combine(_env.WebRootPath ?? "wwwroot", rel);
            await using var stream = new FileStream(abs, FileMode.Create);
            await file.CopyToAsync(stream, ct);
            return "/" + rel.Replace("\\", "/");
        }


        public async Task<string> SaveBase64Async(string base64, string fileNameHint, CancellationToken ct)
        {
            Directory.CreateDirectory(Path.Combine(_env.WebRootPath ?? "wwwroot", "images"));
            var clean = _base64Header.Replace(base64, "");
            var bytes = Convert.FromBase64String(clean);
            var fileName = $"{Guid.NewGuid():N}-{Sanitize(fileNameHint)}.png";
            var rel = Path.Combine("images", fileName).Replace("\\", "/");
            var abs = Path.Combine(_env.WebRootPath ?? "wwwroot", rel);
            await File.WriteAllBytesAsync(abs, bytes, ct);
            return "/" + rel.Replace("\\", "/");
        }


        private static string Sanitize(string input) => string.Join("-", input.Split(Path.GetInvalidFileNameChars()));
    }

}
