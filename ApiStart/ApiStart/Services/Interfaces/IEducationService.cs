using ApiStart.Helpers.DTOs.Educations;

namespace ApiStart.Services.Interfaces
{
    public interface IEducationService
    {
        Task CreateAsync(EducationCreateDto education);
        Task<IEnumerable<EducationDto>> GetAllAsync();
        Task<EducationDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task EditAsync(int id, EducationEditDto education);
        Task<IEnumerable<EducationDto>> GetPaginatedDatasAsync(int page, int size);
    }
}
