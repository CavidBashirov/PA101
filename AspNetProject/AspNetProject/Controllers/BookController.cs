using AspNetProject.Exceptions;
using AspNetProject.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AspNetProject.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookService _bookService;
        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }
        public async Task<IActionResult>  Index(int id)
        {
            try
            {
                return View(await _bookService.GetByIdAsync(id));
            }
            catch (NotFoundException ex)
            {
                return NotFound();
            }
        }
    }
}
