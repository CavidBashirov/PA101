using ApiStart.Data;
using ApiStart.Helpers.DTOs.Teachers;
using ApiStart.Models;
using ApiStart.Services.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace ApiStart.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public TeacherService(AppDbContext context,
                              IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task CreateAsync(TeacherCreateDto teacher)
        {
            await _context.Teachers.AddAsync(_mapper.Map<Teacher>(teacher));
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<TeacherDto>> GetAllAsync()
        {
            return _mapper.Map<IEnumerable<TeacherDto>>(await _context.Teachers.Include(m => m.Education).ToListAsync());
        }
    }
}
