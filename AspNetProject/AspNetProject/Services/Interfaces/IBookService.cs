using AspNetProject.Models;

namespace AspNetProject.Services.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<Book>> GetBySlidersAsync();
        Task<IEnumerable<Book>> GetFeaturesAsync();
        Task<IEnumerable<Book>> GetAllAsync();
        Task<Book> GetByIdAsync(int id);
    }
}
