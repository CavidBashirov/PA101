using System.ComponentModel.DataAnnotations;

namespace AspNetProject.ViewModels.Authors
{
    public class AuthorCreateVM
    {
        [Required]
        public string FullName { get; set; }
        [Required (ErrorMessage = "Input cant't be empty")]
        public int? Age { get; set; }
    }
}
