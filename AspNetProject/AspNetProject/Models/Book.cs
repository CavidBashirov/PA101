namespace AspNetProject.Models
{
    public class Book : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public ICollection<BookImages> BookImages { get; set; }
        public bool IsFeatured { get; set; }

        public ICollection<BookAuthor> BookAuthors { get; set; }
    }
}
