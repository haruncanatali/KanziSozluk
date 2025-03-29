using KanziSozluk.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace KanziSozluk.Application.Common.Interfaces
{
    public interface IFileManager
    {
        Task<string> TakeUploadActionAsync(IFormFile? file, FileRoot root);
        Task<string> UploadAsync(Stream fileStream, string fileName, string contentType, FileRoot root);
        Task<string> UpdateAsync(IFormFile? file, string defaultFileUrl, FileRoot root);
        Task<bool> DeleteAsync(string? fileUrl, FileRoot root);
        Task<MemoryStream> CompressImageAsync(IFormFile file, uint width = 800, uint height = 800, uint quality = 70);
    }
}
