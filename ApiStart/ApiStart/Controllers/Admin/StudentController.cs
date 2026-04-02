using ApiStart.Data;
using ApiStart.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiStart.Controllers.Admin
{
    public class StudentController : BaseAdminController
    {
        private readonly AppDbContext _context;
        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student is null) return NotFound();
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Student request)
        {
            await _context.Students.AddAsync(request);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Create), "Created success");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] Student request)
        {
            var student = await _context.Students.FindAsync(id);
            if (student is null) return NotFound();
            student.FullName = request.FullName ?? student.FullName;
            student.Age = request.Age ?? student.Age;
            student.Email = request.Email ?? student.Email;
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
