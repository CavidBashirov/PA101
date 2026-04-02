using AspNetProject.Data;
using AspNetProject.Exceptions;
using AspNetProject.Models;
using AspNetProject.Services.Interfaces;
using AspNetProject.ViewModels.Authors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspNetProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class AuthorController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IAuthorService _authorService;
        public AuthorController(IAuthorService authorService, AppDbContext context)
        {
            _authorService = authorService;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult>  Index()
        {
            var authors = await _authorService.GetAllAsync();
            return View(authors);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            try
            {
                return View(await _authorService.GetByIdAsync(id));
            }
            catch (NotFoundException)
            {

                return NotFound();
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(AuthorCreateVM request)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            await _authorService.CreateAsync(request);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Edit(int id)
        {
            var author = await _context.Authors.FirstOrDefaultAsync(m => m.Id == id);
            if (author == null)
            {
                return NotFound();
            }
            var editVM = new AuthorEditVM
            {
                Id = author.Id,
                FullName = author.FullName,
                Age = author.Age
            };
            return View(editVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Edit(AuthorEditVM request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View();
                }

                await _authorService.EditAsync(request);
                return RedirectToAction(nameof(Index));
            }
            catch (NotFoundException)
            {
                return NotFound();
            }
           
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _authorService.DeleteAsync(id);
            return Ok();
        }
    }
}
