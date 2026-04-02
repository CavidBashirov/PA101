using System.ComponentModel.DataAnnotations;

namespace AspNetProject.ViewModels.Books
{
    public class BookVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public string CategoryName { get; set; }
        public string MainImage { get; set; }
        public bool IsFeatured { get; set; }
        public List<string> Authors { get; set; } = new List<string>();
    }

    public class BookCreateVM
    {
        [Required(ErrorMessage = "Book name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public double Price { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public int CategoryId { get; set; }

        public bool IsFeatured { get; set; } = false;

        [Required(ErrorMessage = "Please upload at least one image")]
        public IFormFile MainImage { get; set; }

        public List<int> SelectedAuthorIds { get; set; } = new List<int>();
    }
}
