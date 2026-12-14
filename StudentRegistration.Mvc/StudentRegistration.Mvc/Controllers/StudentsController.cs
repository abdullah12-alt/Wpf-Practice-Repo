using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentRegistration.Mvc.Models;
using StudentRegistration.Mvc.Exceptions;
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
            ViewBag.Courses = new SelectList(courses, "Id", "Code", selectedCourseId);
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
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCoursesAsync();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _studentService.CreateStudentAsync(student);
                    TempData["Success"] = "Student created successfully";
                    return RedirectToAction(nameof(Index));
                }
                catch (ConflictException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            await LoadCoursesAsync(student.CourseId);
            return View(student);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var student = await _studentService.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var student = await _studentService.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            await LoadCoursesAsync(student.CourseId);
            return View(student);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.Id)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                await LoadCoursesAsync(student.CourseId);
                return View(student);
            }
            try
            {
                await _studentService.EditStudentAsync(id, student);
            }
            catch (ConflictException ex)
            {
                ModelState.AddModelError(ex.FieldName, ex.Message);
                await LoadCoursesAsync(student.CourseId);
                return View(student);
            }
            TempData["Success"] = "Student updated successfully";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _studentService.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _studentService.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            try
            {
                await _studentService.DeleteStudentAsync(id);
            }
            catch (ConflictException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            TempData["Success"] = "Student deleted successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
