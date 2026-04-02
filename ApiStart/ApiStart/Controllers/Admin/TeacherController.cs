using ApiStart.Helpers.DTOs.Teachers;
using ApiStart.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiStart.Controllers.Admin
{
    public class TeacherController : BaseAdminController
    {
        private readonly ITeacherService _teacherService;

        public TeacherController(ITeacherService teacherService)
        {
            _teacherService = teacherService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TeacherCreateDto request)
        {
            await _teacherService.CreateAsync(request);
            return CreatedAtAction(nameof(Create), "Created success");
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _teacherService.GetAllAsync());
        }
    }
}
