namespace AspNetProject.Services.Interfaces
{
    public interface IFileService
    {
        string GeneratedName(IFormFile file);
        string GetPath(string fileName, params string[] folders);
        Task SaveAsync(IFormFile file, string path);
        void Delete(string path);
        Task<string> GetTemplateAsync(string templateName, Dictionary<string, string> replacements);
    }
}
