using AspNetProject.Models;
using AspNetProject.ViewModels.Authors;

namespace AspNetProject.Services.Interfaces
{
    public interface IAuthorService
    {
        Task<IEnumerable<AuthorVM>> GetAllAsync();
        Task<AuthorDetailVM> GetByIdAsync(int id);
        Task CreateAsync(AuthorCreateVM model);
        Task EditAsync(AuthorEditVM model);
        Task DeleteAsync(int id);
    }
}
