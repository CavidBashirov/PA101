using ApiStart.Helpers.DTOs.Teachers;

namespace ApiStart.Helpers.DTOs.Educations
{
    public class EducationDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CreatedDate { get; set; }
        public List<string> Teachers { get; set; }
    }
}
