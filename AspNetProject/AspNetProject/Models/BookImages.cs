namespace AspNetProject.Models
{
    public class BookImages : BaseEntity
    {
        public string Name { get; set; }
        public bool IsMain { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; }
    }
}
