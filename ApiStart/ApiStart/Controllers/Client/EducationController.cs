using ApiStart.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiStart.Controllers.Client
{
    public class EducationController : BaseClientController
    {
        private readonly IEducationService _educationService;
        public EducationController(IEducationService educationService)
        {
            _educationService = educationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _educationService.GetAllAsync());
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPaginated([FromQuery] int page, [FromQuery] int size)
        {
            return Ok(await _educationService.GetPaginatedDatasAsync(page,size));
        }
    }
}
