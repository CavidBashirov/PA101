using ApiStart.Helpers.DTOs.Teachers;

namespace ApiStart.Services.Interfaces
{
    public interface ITeacherService
    {
        Task<IEnumerable<TeacherDto>> GetAllAsync();
        Task CreateAsync(TeacherCreateDto teacher);
    }
}
