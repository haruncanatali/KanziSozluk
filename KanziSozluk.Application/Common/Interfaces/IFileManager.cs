using KanziSozluk.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace KanziSozluk.Application.Common.Interfaces
{
    public interface IFileManager
    {
        string Upload(IFormFile? file, FileRoot rootFolder);
        void Delete(string mainUrl);
    }
}
