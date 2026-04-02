using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services.Interfaces
{
    public interface IFileService
    {
        string GeneratedName(IFormFile file);
        string GetPath(string fileName, params string[] folders);
        Task SaveAsync(IFormFile file, string path);
        void Delete(string path);
    }
}
