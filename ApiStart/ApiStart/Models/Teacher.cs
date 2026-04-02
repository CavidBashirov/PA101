using System.ComponentModel.DataAnnotations;

namespace ApiStart.Models
{
    public class Teacher : BaseEntity
    {
        public string FullName { get; set; }
        public int Age { get; set; }
        public int EducationId { get; set; }
        public Education Education { get; set; }
    }
}
