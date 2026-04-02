using ApiStart.Helpers.DTOs.Educations;
using ApiStart.Helpers.DTOs.Teachers;
using ApiStart.Models;
using AutoMapper;

namespace ApiStart.Helpers
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<EducationCreateDto, Education>();
            CreateMap<EducationEditDto, Education>();
            CreateMap<Education, EducationDto>().ForMember(dest => dest.CreatedDate,
                                                           opt => opt.MapFrom(src => src.CreatedDate.ToString("MM/dd/yyyy")))
                                                .ForMember(dest => dest.Teachers,
                                                           opt => opt.MapFrom(src => src.Teachers.Select(m=>m.FullName).ToList()));

            CreateMap<TeacherCreateDto, Teacher>();
            CreateMap<Teacher, TeacherDto>().ForMember(dest => dest.Education,
                                                           opt => opt.MapFrom(src => src.Education.Name)); ;
        }
    }
}
