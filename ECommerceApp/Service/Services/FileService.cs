using Microsoft.AspNetCore.Http;
using Service.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;

namespace Service.Services
{
    public class FileService : IFileService
    {
        private readonly IHostEnvironment _env;
        public FileService(IHostEnvironment env)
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
            return Path.Combine(_env.ContentRootPath,string.Join("/", folders), fileName);
        }

        public async Task SaveAsync(IFormFile file, string path)
        {
            using (FileStream stream = new(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
        }
    }
}
