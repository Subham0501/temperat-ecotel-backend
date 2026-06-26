using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using TemperatEcotel.Application.Interfaces.Services;

namespace TemperatEcotel.Infrastructure.Services
{
    public class LocalImageStorageService : IImageStorageService
    {
        private readonly string _uploadDirectory;
        private readonly string _publicBaseUrl;

        public LocalImageStorageService(IWebHostEnvironment environment, IConfiguration configuration)
        {
            var webRoot = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");
            _uploadDirectory = Path.Combine(webRoot, "uploads", "rooms");
            Directory.CreateDirectory(_uploadDirectory);

            _publicBaseUrl = configuration["Storage:PublicBaseUrl"]?.TrimEnd('/') ?? string.Empty;
        }

        public async Task<string> UploadImageAsync(Stream fileStream, string fileName)
        {
            var extension = Path.GetExtension(fileName);
            if (string.IsNullOrWhiteSpace(extension))
            {
                extension = ".jpg";
            }

            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
            if (!allowed.Contains(extension, StringComparer.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Only JPG, PNG, WEBP, and GIF images are allowed.");
            }

            var storedName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
            var fullPath = Path.Combine(_uploadDirectory, storedName);

            await using var output = File.Create(fullPath);
            await fileStream.CopyToAsync(output);

            var relativePath = $"/uploads/rooms/{storedName}";
            return string.IsNullOrEmpty(_publicBaseUrl) ? relativePath : $"{_publicBaseUrl}{relativePath}";
        }
    }
}
