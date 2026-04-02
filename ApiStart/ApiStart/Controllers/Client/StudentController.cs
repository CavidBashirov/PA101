using ApiStart.Data;
using ApiStart.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiStart.Controllers.Client
{
    public class StudentController : BaseClientController
    {
        private readonly AppDbContext _context;
        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _context.Students.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var student = await _context.Students.FindAsync(id);
            return student is null ? NotFound() : Ok(student);
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string str)
        {
            return Ok(await _context.Students.Where(s => s.FullName.Contains(str)).ToListAsync());
        }
    }
}
