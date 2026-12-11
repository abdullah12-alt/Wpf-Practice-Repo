using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentRegistration.Mvc.Services.Interfaces;

namespace StudentRegistration.Mvc.Controllers
{

    public class StudentsController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly ICourseService _courseService;
        private async Task LoadCoursesAsync(int? selectedCourseId = null)
        {
            var courses = await _courseService.GetAllAsync();
            ViewBag.Courses = new SelectList(courses, "Id", "Name", selectedCourseId);
        }
        public StudentsController(IStudentService studentService, ICourseService courseService)
        {
            _studentService = studentService;
            _courseService = courseService;
        }
        public async Task<IActionResult> Index(string? search, int? courseId)
        {
            var students = await _studentService.GetAllAsync(search, courseId);
            ViewBag.Search = search;    
            await LoadCoursesAsync(courseId);
            return View(students);
        }
    }
}
