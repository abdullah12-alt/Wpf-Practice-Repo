using Microsoft.EntityFrameworkCore;
using StudentRegistration.Api.Data;
using StudentRegistration.Api.DTOs.Student;
using StudentRegistration.Api.Models;
using StudentRegistration.Api.Services.Interfaces;
using System.Linq.Expressions;

namespace StudentRegistration.Api.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;
        private static readonly Expression<Func<Student, StudentResponseDto>> StudentToDto = s => new StudentResponseDto
        {
            Id = s.Id,
            FirstName = s.FirstName,
            LastName = s.LastName,
            Email = s.Email,
            Phone = s.Phone,
            DateOfBirth = s.DateOfBirth,
            Gender = s.Gender,
            Address = s.Address,
            CourseId = s.CourseId,
            CourseName = s.Course.Name,
            EnrollmentDate = s.EnrollmentDate
        };
        public StudentService (AppDbContext context)
        {
            _context = context;
        }
        public async Task<StudentResponseDto> CreateStudentAsync(StudentCreateDto studentDto)
        {
            var email = studentDto.Email.Trim().ToLowerInvariant();
            if (!await _context.Courses.AnyAsync(c => c.Id == studentDto.CourseId)) throw new Exception($"Course with id {studentDto.CourseId} not found."); // Generic exceptions for now, will be changed later.
            if (await _context.Students.AnyAsync(s => s.Email == email)) throw new Exception("A student with this email already exists.");
            var student = new Student
            {
                FirstName = studentDto.FirstName.Trim(),
                LastName = studentDto.LastName.Trim(),
                Email = email,
                Phone = studentDto.Phone.Trim(),
                DateOfBirth = studentDto.DateOfBirth,
                Gender = studentDto.Gender.Trim(),
                Address = studentDto.Address.Trim(),
                CourseId = studentDto.CourseId,
            };
            try
            {
                _context.Students.Add(student);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while creating student.", ex);
            }
            return await _context.Students.AsNoTracking().Where(s => s.Id == student.Id).Select(StudentToDto).FirstAsync();
        }

        public async Task DeleteStudentAsync(int id)
        {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == id && s.IsActive == true) ?? throw new Exception($"Student with id {id} not found.");
            student.IsActive = false;
            await _context.SaveChangesAsync();
        }

        public async Task<List<StudentResponseDto>> GetAllAsync(string? search, int? courseId, string? sortBy, string? sortOrder)
        {
            var query = _context.Students.AsNoTracking().Where(s => s.IsActive);
            if (courseId.HasValue)
            {
                query = query.Where(s => s.CourseId == courseId.Value);
            }
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim().ToLowerInvariant();
                query = query.Where(s => s.FirstName.ToLower().Contains(search) || s.LastName.ToLower().Contains(search) || s.Email.ToLower().Contains(search));
            }
            return await query.OrderBy(s => s.Id).Select(StudentToDto).ToListAsync();
        }

        public async Task<StudentResponseDto> GetStudentByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<StudentResponseDto>> GetStudentsByCourseIdAsync(int courseId)
        {
            throw new NotImplementedException();
        }

        public async Task UpdateStudentAsync(int id, StudentUpdateDto studentDto)
        {
            throw new NotImplementedException();
        }
    }
}
