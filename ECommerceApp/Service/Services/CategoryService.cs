using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.Categories;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepo;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CategoryService(ICategoryRepository categoryRepo,
                               IFileService fileService,
                               IMapper mapper,
                               IHttpContextAccessor httpContextAccessor)
        {
            _categoryRepo = categoryRepo;
            _fileService = fileService;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
      
        public async Task CreateAsync(CategoryCreateDto category)
        {
            string fileName = _fileService.GeneratedName(category.Image);
            string path = _fileService.GetPath(fileName,"wwwroot","assets","images");
            await _fileService.SaveAsync(category.Image, path);
            var newCategory = _mapper.Map<Category>(category);
            newCategory.Image = fileName;
            await _categoryRepo.CreateAsync(newCategory);
        }

        public async Task<IEnumerable<CategoryUIDto>> GetAllAsync()
        {
            var request = _httpContextAccessor.HttpContext.Request;
            var baseUrl = $"{request.Scheme}://{request.Host}{request.PathBase}";
            var categories = await _categoryRepo.GetAllAsync();

            // Pass the BaseUrl into the mapper
            var mappedDatas = _mapper.Map<IEnumerable<CategoryUIDto>>(categories, opt => {
                opt.Items["BaseUrl"] = baseUrl;
            });
            return mappedDatas;
        }
    }
}
