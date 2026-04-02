using AspNetProject.Data;
using AspNetProject.Exceptions;
using AspNetProject.Models;
using AspNetProject.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AspNetProject.Services
{
    public class BookService : IBookService
    {

        private readonly AppDbContext _context;
        public BookService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _context.Books.Include(m => m.BookImages)
                                       .Include(m => m.BookAuthors)
                                       .ThenInclude(m => m.Author)
                                       .ToListAsync();
        }

        public async Task<Book> GetByIdAsync(int id)
        {
            Book? book = await _context.Books.Where(m=>m.Id == id)
                                             .Include(m=>m.Category)
                                             .Include(m => m.BookImages)
                                             .Include(m => m.BookAuthors)
                                             .ThenInclude(m => m.Author)
                                             .FirstOrDefaultAsync();

            return book is null ? throw new NotFoundException() : book;
        }

        public async Task<IEnumerable<Book>> GetBySlidersAsync()
        {
            return await _context.Books.Where(m => m.IsFeatured)
                                       .Include(m => m.BookImages)
                                       .OrderByDescending(m => m.Id)
                                       .Take(2)
                                       .ToListAsync();
        }

        public async Task<IEnumerable<Book>> GetFeaturesAsync()
        {
            return await _context.Books.Where(m => m.IsFeatured)
                                               .Include(m => m.BookImages)
                                               .Include(m => m.BookAuthors)
                                               .ThenInclude(m => m.Author)
                                               .OrderByDescending(m => m.Id)
                                               .ToListAsync();
        }
    }
}
