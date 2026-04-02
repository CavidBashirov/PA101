using AutoMapper;
using Domain.Entities;
using Service.Helpers.DTOs.Categories;

namespace Service.Helpers.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Category, CategoryUIDto>().ForMember(dest => dest.Image, opt => opt.MapFrom((src, dest, destMember, context) =>
            {
                if (context.Items.TryGetValue("BaseUrl", out var baseUrl))
                {
                    return $"{baseUrl}/assets/images/{src.Image}";
                }
                return src.Image;
            })); ;
            CreateMap<CategoryCreateDto, Category>();
        }
    }
}
