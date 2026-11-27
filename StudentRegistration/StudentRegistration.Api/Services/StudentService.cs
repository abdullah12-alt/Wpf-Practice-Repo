using Microsoft.EntityFrameworkCore;
using StudentRegistration.Api.Data;
using StudentRegistration.Api.DTOs.Student;
using StudentRegistration.Api.Models;
using StudentRegistration.Api.Services.Interfaces;

namespace StudentRegistration.Api.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;
        public StudentService (AppDbContext context)
        {
            _context = context;
        }
        public async Task<StudentResponseDto> CreateStudentAsync(StudentCreateDto studentDto)
        {
            var FirstName = studentDto.FirstName.Trim();
            var LastName = studentDto.LastName.Trim();
            var Email = studentDto.Email.Trim().ToLowerInvariant();
            var Phone = studentDto.Phone.Trim();
            var DateOfBirth = studentDto.DateOfBirth;
            var Gender = studentDto.Gender.Trim();
            var Address = studentDto.Address.Trim();
            var CourseId = studentDto.CourseId;

            if (await _context.Students.AnyAsync(s => s.Email == Email))
            {
                throw new ArgumentException("A student with the same email already exists.");
            }
            var Student = new Student
            {
                FirstName = FirstName,
                LastName = LastName,
                Email = Email,
                Phone = Phone,
                DateOfBirth = DateOfBirth,
                Gender = Gender,
                Address = Address,
                CourseId = CourseId,
            };
            try
            {
                _context.Students.Add(Student);
                await _context.SaveChangesAsync();
            }
            catch
            {
                throw new Exception("An error occurred while creating the student.");

            }
            return new StudentResponseDto
            {
                Id = Student.Id,
                FirstName = Student.FirstName,
                LastName = Student.LastName,
                Email = Student.Email,
                Phone = Student.Phone,
                DateOfBirth = Student.DateOfBirth,
                Gender = Student.Gender,
                Address = Student.Address,
                CourseId = Student.CourseId
            };
        }

        public Task DeleteStudentAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<StudentResponseDto>> GetAllAsync(string? search, int? courseId, string? sortBy, string? sortOrder)
        {
            throw new NotImplementedException();
        }

        public Task<StudentResponseDto> GetStudentByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<StudentResponseDto>> GetStudentsByCourseIdAsync(int courseId)
        {
            throw new NotImplementedException();
        }

        public Task UpdateStudentAsync(int id, StudentUpdateDto studentDto)
        {
            throw new NotImplementedException();
        }
    }
}
