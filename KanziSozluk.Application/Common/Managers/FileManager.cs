using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Domain.Enums;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace KanziSozluk.Application.Common.Managers
{
    public class FileManager : IFileManager
    {
        private readonly IHostingEnvironment _hostingEnvironment;

        public FileManager(IHostingEnvironment hostingEnvironment)
        {
            _hostingEnvironment = hostingEnvironment;
        }

        public void Delete(string mainUrl)
        {
            var path = Path.Combine(_hostingEnvironment.ContentRootPath, mainUrl);

            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        public string Upload(IFormFile? file, FileRoot root)
        {
            string uploadFolder = Path.Combine(_hostingEnvironment.ContentRootPath, "wwwroot", root.ToString());

            bool exists = Directory.Exists(uploadFolder);

            if (!exists)
                Directory.CreateDirectory(uploadFolder);

            if (file is not { Length: > 0 })
            {
                switch (root)
                {
                    case FileRoot.UserProfile:
                        return FileRoot.UserProfile + "/default_user_profile.jpg";
                    default:
                        return FileRoot.UserProfile + "/default_user_profile.jpg";
                }
            }

            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName).ToLower();
            var path = Path.Combine(_hostingEnvironment.ContentRootPath, "wwwroot", root.ToString(), fileName);
            using (var stream = new FileStream(path, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            var url = Path.Combine(root.ToString(), fileName);
            return url;
        }
    }
}
