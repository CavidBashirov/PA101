using Domain.Entities;
using Service.Helpers.DTOs.Categories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryUIDto>> GetAllAsync();
        Task CreateAsync(CategoryCreateDto category);
    }
}
