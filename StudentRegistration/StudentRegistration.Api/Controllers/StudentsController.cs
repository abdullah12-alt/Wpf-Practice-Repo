using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentRegistration.Api.DTOs.Student;
using StudentRegistration.Api.Services.Interfaces;

namespace StudentRegistration.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        public readonly IStudentService _studentService;
        public StudentsController (IStudentService studentService)
        {
            _studentService = studentService;
        }
        [HttpGet]
        public async Task<ActionResult<List<StudentResponseDto>>> GetAll([FromQuery] string? search, [FromQuery] int? courseId, [FromQuery] string? sortBy, [FromQuery] string? sortOrder)
        {
            var students = await _studentService.GetAllAsync(search, courseId, sortBy, sortOrder);
            return Ok(students);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<StudentResponseDto>> GetById(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            return Ok(student);
        }
        [HttpGet("course/{courseId}")]
        public async Task<ActionResult<List<StudentResponseDto>>> GetByCourseId(int courseId)
        {
            var students = await _studentService.GetStudentsByCourseIdAsync(courseId);
            return Ok(students);
        }
    }
}
