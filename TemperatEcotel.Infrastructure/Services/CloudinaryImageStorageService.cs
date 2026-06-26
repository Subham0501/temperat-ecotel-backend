using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using TemperatEcotel.Application.Interfaces.Services;

namespace TemperatEcotel.Infrastructure.Services
{
    public class CloudinaryImageStorageService : IImageStorageService
    {
        private readonly IConfiguration _config;

        public CloudinaryImageStorageService(IConfiguration config)
        {
            _config = config;
        }

        public Task<string> UploadImageAsync(Stream fileStream, string fileName)
        {
            // In a production layout with Cloudinary setup:
            // var cloudinary = new Cloudinary(new Account(cloud, apiKey, apiSecret));
            // var uploadParams = new ImageUploadParams() { File = new FileDescription(fileName, fileStream) };
            // var result = await cloudinary.UploadAsync(uploadParams);
            // return result.SecureUrl.ToString();

            // Mock implementation: returns a curated hotel image URL from Unsplash based on file type/name
            string mockUrl = "https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=800&q=80"; // Premium hotel exterior
            
            if (fileName.Contains("deluxe", StringComparison.OrdinalIgnoreCase))
            {
                mockUrl = "https://images.unsplash.com/photo-1582719508461-905c673771fd?auto=format&fit=crop&w=800&q=80"; // Deluxe room
            }
            else if (fileName.Contains("standard", StringComparison.OrdinalIgnoreCase))
            {
                mockUrl = "https://images.unsplash.com/photo-1590490360182-c33d57733427?auto=format&fit=crop&w=800&q=80"; // Standard room
            }
            else if (fileName.Contains("thamel", StringComparison.OrdinalIgnoreCase) || fileName.Contains("attraction", StringComparison.OrdinalIgnoreCase))
            {
                mockUrl = "https://images.unsplash.com/photo-1544735716-392fe2489ffa?auto=format&fit=crop&w=800&q=80"; // Kathmandu temple/street
            }

            return Task.FromResult(mockUrl);
        }
    }
}
