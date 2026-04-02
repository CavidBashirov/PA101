using Microsoft.AspNetCore.Mvc;
using Service.Helpers.DTOs.Categories;
using Service.Services.Interfaces;

namespace ECommerceApp.Controllers.Admin
{
    public class CategoryController : BaseAdminController
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CategoryCreateDto request)
        {
            await _categoryService.CreateAsync(request);
            return CreatedAtAction(nameof(Create), "Created success");
        }

    }
}
