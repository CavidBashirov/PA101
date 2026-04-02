using AspNetProject.Data;
using AspNetProject.Models;
using AspNetProject.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AspNetProject.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;
        public CategoryService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _context.Categories.Include(m=>m.Books).ToListAsync();
        }
    }
}
