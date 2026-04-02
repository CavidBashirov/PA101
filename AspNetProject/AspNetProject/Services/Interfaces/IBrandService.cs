using AspNetProject.Models;
using AspNetProject.ViewModels.Brands;

namespace AspNetProject.Services.Interfaces
{
    public interface IBrandService
    {
        Task<IEnumerable<Brand>> GetAllAsync();
        Task<IEnumerable<BrandVM>> GetAllAdminAsync();
        Task CreateAsync(BrandCreateVM model);
        Task DeleteAsync(int id);
    }
}
