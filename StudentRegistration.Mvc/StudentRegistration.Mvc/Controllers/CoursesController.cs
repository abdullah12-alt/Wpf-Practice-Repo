using Microsoft.AspNetCore.Mvc;
using StudentRegistration.Mvc.Services.Interfaces;

namespace StudentRegistration.Mvc.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ICourseService _courseService;
        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }
        public async Task<IActionResult> Index()
        {
            var courses = await _courseService.GetAllAsync();
            return View(courses);
        }
    }
}
