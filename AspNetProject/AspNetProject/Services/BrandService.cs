using AspNetProject.Data;
using AspNetProject.Exceptions;
using AspNetProject.Models;
using AspNetProject.Services.Interfaces;
using AspNetProject.ViewModels.Brands;
using Microsoft.EntityFrameworkCore;

namespace AspNetProject.Services
{
    public class BrandService : IBrandService
    {
        private readonly AppDbContext _context;
        private readonly IFileService _fileService;
      
        public BrandService(AppDbContext context, 
                            IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        public async Task CreateAsync(BrandCreateVM model)
        {
            string fileName = _fileService.GeneratedName(model.UploadImage);
            string path = _fileService.GetPath(fileName, "client", "images");
            await _fileService.SaveAsync(model.UploadImage, path);
            await _context.Brands.AddAsync(new Brand { Image = fileName });
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var brand = await _context.Brands.FindAsync(id);
            if (brand == null) throw new NotFoundException();
            string path = _fileService.GetPath(brand.Image, "client", "images");
            _fileService.Delete(path);
            _context.Brands.Remove(brand);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<BrandVM>> GetAllAdminAsync()
        {
            return await _context.Brands.Select(m => new BrandVM
            {
                Id = m.Id,
                Image = m.Image
            }).OrderByDescending(m => m.Id).ToListAsync();
        }

        public async Task<IEnumerable<Brand>> GetAllAsync()
        {
            return await _context.Brands.OrderByDescending(m =>m.Id).Take(5).ToListAsync();
        }
    }
}
