using Microsoft.EntityFrameworkCore;
using StudentRegistration.Api.Data;
using StudentRegistration.Api.DTOs.Student;
using StudentRegistration.Api.Models;
using StudentRegistration.Api.Services.Interfaces;
using StudentRegistration.Api.Middleware;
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
            if (!await _context.Courses.AnyAsync(c => c.Id == studentDto.CourseId)) throw new ExceptionMiddleware.NotFoundException($"Course with id {studentDto.CourseId} was not found.");
            if (await _context.Students.AnyAsync(s => s.Email == email)) throw new ExceptionMiddleware.ConflictException("A student with this email already exists.");
            var student = new Student
            {
                FirstName = studentDto.FirstName.Trim(),
                LastName = studentDto.LastName.Trim(),
                Email = email,
                Phone = studentDto.Phone.Trim(),
                DateOfBirth = studentDto.DateOfBirth!.Value,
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
            var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == id && s.IsActive) ?? throw new ExceptionMiddleware.NotFoundException($"Student with id {id} was not found.");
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
                search = search.Trim();
                query = query.Where(s => (s.FirstName + " " + s.LastName).Contains(search) || s.Email.Contains(search));
            }
            var descending = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);
            IOrderedQueryable<Student> orderedQuery = sortBy?.ToLowerInvariant() switch
            {
                "firstname" => descending ? query.OrderByDescending(s => s.FirstName) : query.OrderBy(s => s.FirstName),
                "lastname" => descending ? query.OrderByDescending(s => s.LastName) : query.OrderBy(s => s.LastName),
                "email" => descending ? query.OrderByDescending(s => s.Email) : query.OrderBy(s => s.Email),
                "dateofbirth" => descending ? query.OrderByDescending(s => s.DateOfBirth) : query.OrderBy(s => s.DateOfBirth),
                "gender" => descending ? query.OrderByDescending(s => s.Gender) : query.OrderBy(s => s.Gender),
                "address" => descending ? query.OrderByDescending(s => s.Address) : query.OrderBy(s => s.Address),
                "enrollmentdate" => descending ? query.OrderByDescending(s => s.EnrollmentDate) : query.OrderBy(s => s.EnrollmentDate),
                _ => descending ? query.OrderByDescending(s => s.Id) : query.OrderBy(s => s.Id)
            };
            return await orderedQuery.ThenBy(s => s.Id).Select(StudentToDto).ToListAsync();
        }

        public async Task<StudentResponseDto> GetStudentByIdAsync(int id)
        {
            var query = _context.Students.AsNoTracking().Where(s => s.Id == id && s.IsActive);
            var student = await query.Select(StudentToDto).FirstOrDefaultAsync() ?? throw new ExceptionMiddleware.NotFoundException($"Student with id {id} was not found.");
            return student;
        }

        public async Task<List<StudentResponseDto>> GetStudentsByCourseIdAsync(int courseId)
        {
            if (!await _context.Courses.AnyAsync(c => c.Id == courseId))
            {
                throw new ExceptionMiddleware.NotFoundException($"Course with id {courseId} was not found.");
            }
            var query = _context.Students.AsNoTracking().Where(s => s.CourseId == courseId && s.IsActive);
            var students = await query.OrderBy(s => s.Id).Select(StudentToDto).ToListAsync();
            return students;
        }

        public async Task UpdateStudentAsync(int id, StudentUpdateDto studentDto)
        {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == id && s.IsActive) ?? throw new ExceptionMiddleware.NotFoundException($"Student with id {id} was not found.");
            if (!await _context.Courses.AnyAsync(c => c.Id == studentDto.CourseId)) 
            {
                throw new ExceptionMiddleware.NotFoundException($"Course with id {studentDto.CourseId} was not found.");
            }
            var email = studentDto.Email.Trim().ToLowerInvariant();
            if (await _context.Students.AnyAsync(s => s.Email == email && s.Id != id))
            {
                throw new ExceptionMiddleware.ConflictException("A student with this email already exists.");
            }
            student.FirstName = studentDto.FirstName.Trim();
            student.LastName = studentDto.LastName.Trim();
            student.Email = email;
            student.Phone = studentDto.Phone.Trim();
            student.DateOfBirth = studentDto.DateOfBirth!.Value;
            student.Gender = studentDto.Gender.Trim();
            student.Address = studentDto.Address.Trim();
            student.CourseId = studentDto.CourseId;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while updating student.", ex);
            }
        }
    }
}
