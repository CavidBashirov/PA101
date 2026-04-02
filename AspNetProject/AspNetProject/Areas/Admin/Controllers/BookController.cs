using AspNetProject.Data;
using AspNetProject.Exceptions;
using AspNetProject.Models;
using AspNetProject.Services.Interfaces;
using AspNetProject.ViewModels.Books;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspNetProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BookController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IBookService _bookService;

        public BookController(IBookService bookService, AppDbContext context)
        {
            _bookService = bookService;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var books = await _bookService.GetAllAsync();

            var bookVMs = books.Select(b => new BookVM
            {
                Id = b.Id,
                Name = b.Name,
                Description = b.Description,
                Price = b.Price,
                CategoryName = b.Category?.Name ?? "N/A",
                MainImage = b.BookImages?.FirstOrDefault(bi => bi.IsMain)?.Name ?? string.Empty,
                IsFeatured = b.IsFeatured,
                Authors = b.BookAuthors?.Select(ba => ba.Author.FullName).ToList() ?? new List<string>()
            }).ToList();

            return View(bookVMs);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books.FirstOrDefaultAsync(m => m.Id == id);
            if (book == null)
            {
                return NotFound();
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _context.Categories.ToListAsync();
            var authors = await _context.Authors.ToListAsync();

            ViewBag.Categories = categories;
            ViewBag.Authors = authors;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(BookCreateVM request)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _context.Categories.ToListAsync();
                var authors = await _context.Authors.ToListAsync();
                ViewBag.Categories = categories;
                ViewBag.Authors = authors;
                return View();
            }

            // Create new book
            var book = new Book
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                CategoryId = request.CategoryId,
                IsFeatured = request.IsFeatured
            };

            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();

            // Handle main image upload
            if (request.MainImage != null)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(request.MainImage.FileName);
                var uploadPath = Path.Combine("wwwroot", "client", "images");

                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                var filePath = Path.Combine(uploadPath, fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await request.MainImage.CopyToAsync(fileStream);
                }

                var bookImage = new BookImages
                {
                    Name = fileName,
                    IsMain = true,
                    BookId = book.Id
                };

                await _context.BookImages.AddAsync(bookImage);
            }

            // Add authors to book
            if (request.SelectedAuthorIds.Any())
            {
                foreach (var authorId in request.SelectedAuthorIds)
                {
                    var bookAuthor = new BookAuthor
                    {
                        BookId = book.Id,
                        AuthorId = authorId
                    };

                    await _context.BookAuthors.AddAsync(bookAuthor);
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
