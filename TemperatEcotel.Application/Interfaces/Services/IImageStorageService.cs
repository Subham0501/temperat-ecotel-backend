using System.IO;
using System.Threading.Tasks;

namespace TemperatEcotel.Application.Interfaces.Services
{
    public interface IImageStorageService
    {
        Task<string> UploadImageAsync(Stream fileStream, string fileName);
    }
}
