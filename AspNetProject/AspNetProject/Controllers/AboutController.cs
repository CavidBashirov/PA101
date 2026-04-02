using AspNetProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace AspNetProject.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
