using Microsoft.AspNetCore.Http;

namespace Service.Helpers.DTOs.Categories
{
    public class CategoryCreateDto
    {
        public string Name { get; set; }
        public IFormFile Image { get; set; }
    }
}
