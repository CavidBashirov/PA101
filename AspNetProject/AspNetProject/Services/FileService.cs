using AspNetProject.Data;
using AspNetProject.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AspNetProject.Services
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;
        public FileService(IWebHostEnvironment env)
        {
            _env = env;
        }
        public void Delete(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        public string GeneratedName(IFormFile file)
        {
            return Guid.NewGuid().ToString() + "_" + file.FileName;
        }

        public string GetPath(string fileName, params string[] folders)
        {
            return Path.Combine(_env.WebRootPath, string.Join("/",folders), fileName);
        }

        public async Task SaveAsync(IFormFile file, string path)
        {
            using (FileStream stream = new(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
        }

        public async Task<string> GetTemplateAsync(string templateName, Dictionary<string, string> replacements)
        {
            var templatePath = Path.Combine(_env.WebRootPath, "client/templates", $"{templateName}.html");

            if (!File.Exists(templatePath))
            {
                throw new FileNotFoundException($"Template file not found: {templatePath}");
            }

            string htmlContent = await File.ReadAllTextAsync(templatePath);

            foreach (var replacement in replacements)
            {
                htmlContent = htmlContent.Replace($"{{{{{replacement.Key}}}}}", replacement.Value);
            }

            return htmlContent;
        }
    }
}
