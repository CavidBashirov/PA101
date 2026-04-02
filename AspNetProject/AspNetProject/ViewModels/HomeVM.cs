using AspNetProject.Models;

namespace AspNetProject.ViewModels
{
    public class HomeVM
    {
        public IEnumerable<Book> SliderBooks { get; set; }
        public IEnumerable<Brand> Brands { get; set; }
        public IEnumerable<Book> FeaturedBooks { get; set; }
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Book> Books { get; set; }
    }
}
