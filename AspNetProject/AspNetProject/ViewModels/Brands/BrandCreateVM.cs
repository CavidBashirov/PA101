using System.ComponentModel.DataAnnotations;

namespace AspNetProject.ViewModels.Brands
{
    public class BrandCreateVM
    {
        [Required]
        public IFormFile UploadImage { get; set; }
    }
}
