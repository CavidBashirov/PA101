using AspNetProject.Data;
using AspNetProject.Exceptions;
using AspNetProject.Models;
using AspNetProject.Services.Interfaces;
using AspNetProject.ViewModels.Authors;
using Azure.Core;
using Microsoft.EntityFrameworkCore;

namespace AspNetProject.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly AppDbContext _context;
        public AuthorService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(AuthorCreateVM model)
        {
            await _context.Authors.AddAsync(new Author { FullName = model.FullName, Age = (int)model.Age });
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var author = await _context.Authors.FirstOrDefaultAsync(m => m.Id == id);
            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
        }

        public async Task EditAsync(AuthorEditVM model)
        {
            var author = await _context.Authors.FirstOrDefaultAsync(m => m.Id == model.Id);
            if (author is null) throw new NotFoundException();
            author.FullName = model.FullName;
            author.Age = model.Age;
            _context.Authors.Update(author);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<AuthorVM>> GetAllAsync()
        {
            return await _context.Authors.Select(m => new AuthorVM
            {
                FullName = m.FullName,
                Age = m.Age,
                Id = m.Id
            }).OrderByDescending(m=>m.Id).ToListAsync();
        }

        public async Task<AuthorDetailVM> GetByIdAsync(int id)
        {
            var author = await _context.Authors.Where(m => m.Id == id)
                                               .Include(m=>m.BookAuthors)
                                               .ThenInclude(m=>m.Book)
                                               .Select(m => new AuthorDetailVM
            {
                FullName = m.FullName,
                Age = m.Age,
                Books = m.BookAuthors.Select(m=>m.Book.Name).ToArray()
                
            }).FirstOrDefaultAsync();

            return author is null ? throw new NotFoundException() : author;
        }
    }
}
