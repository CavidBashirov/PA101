using ApiStart.Data;
using ApiStart.Helpers.DTOs.Educations;
using ApiStart.Helpers.Exceptions;
using ApiStart.Models;
using ApiStart.Services.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace ApiStart.Services
{
    public class EducationService : IEducationService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public EducationService(AppDbContext context,
                                IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task CreateAsync(EducationCreateDto education)
        {
            await _context.Educations.AddAsync(_mapper.Map<Education>(education));
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<EducationDto>> GetAllAsync()
        {
            var educations = await _context.Educations.Include(m=>m.Teachers).ToListAsync();
            return _mapper.Map<IEnumerable<EducationDto>>(educations);
            
        }

        public async Task DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<EducationDto> GetByIdAsync(int id)
        {
            var education = await _context.Educations.FindAsync(id);
            if (education is null) throw new NotFoundException();
            return _mapper.Map<EducationDto>(education);
        }

        public async Task EditAsync(int id, EducationEditDto education)
        {
            var existEducation = await _context.Educations.FindAsync(id) ?? throw new NotFoundException();
            _mapper.Map(education, existEducation);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<EducationDto>> GetPaginatedDatasAsync(int page, int size)
        {
            var pagedDatas = await _context.Educations.Skip((page * size) - size).Take(size).Include(m => m.Teachers).ToListAsync();
            return _mapper.Map<IEnumerable<EducationDto>>(pagedDatas);
        }
    }
}
