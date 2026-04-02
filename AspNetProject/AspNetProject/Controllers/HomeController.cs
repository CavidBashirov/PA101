using AspNetProject.Data;
using AspNetProject.Models;
using AspNetProject.Services.Interfaces;
using AspNetProject.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AspNetProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IBrandService _brandService;
        private readonly ICategoryService _categoryService;
        public HomeController(IBookService bookService,
                              IBrandService brandService,
                              ICategoryService categoryService)
        {
            _bookService = bookService;
            _brandService = brandService;
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<Book> sliderBooks = await _bookService.GetBySlidersAsync();
            IEnumerable<Brand> brands = await _brandService.GetAllAsync();
            IEnumerable<Book> featuredBooks = await _bookService.GetFeaturesAsync();
            IEnumerable<Category> categories = await _categoryService.GetAllAsync();
            IEnumerable<Book> books = await _bookService.GetAllAsync();

            HomeVM model = new()
            {
                SliderBooks = sliderBooks,
                Brands = brands,
                FeaturedBooks = featuredBooks,
                Categories = categories,
                Books = books
            };

           
            return View(model);
        }
    }
}
