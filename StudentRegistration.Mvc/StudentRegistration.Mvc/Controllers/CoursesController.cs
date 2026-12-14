using Microsoft.AspNetCore.Mvc;
using StudentRegistration.Mvc.Exceptions;
using StudentRegistration.Mvc.Models;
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
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Course course)
        {
            if (!ModelState.IsValid)
            {
                return View(course);
            }
            try
            {
                await _courseService.CreateCourseAsync(course);
            }
            catch (ConflictException ex)
            {
                ModelState.AddModelError(ex.FieldName, ex.Message);
                return View(course);
            }
            TempData["Success"] = "Course created successfully";
            return RedirectToAction(nameof(Index));

        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var course = await _courseService.GetByIdAsync(id);
            if (course == null)
            {
                return NotFound();
            }
            return View(course);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Course course)
        {
            if (id != course.Id)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return View(course);
            }
            try
            {
                await _courseService.EditCourseAsync(id, course);
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ConflictException ex)
            {
                ModelState.AddModelError(ex.FieldName, ex.Message);
                return View(course);
            }
            TempData["Success"] = "Course updated successfully";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _courseService.GetByIdAsync(id);
            if (course == null)
            {
                return NotFound();
            }
            return View(course);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _courseService.GetByIdAsync(id);
            if (course == null)
            {
                return NotFound();
            }
            try
            {
                await _courseService.DeleteCourseAsync(id);
            }
            catch (ConflictException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            TempData["Success"] = "Course deleted successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
