using System.ComponentModel.DataAnnotations;

namespace AspNetProject.ViewModels.Authors
{
    public class AuthorEditVM
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string FullName { get; set; }
        [Required]
        public int Age { get; set; }
    }
}
