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
            var Email = studentDto.Email.Trim();
            var Phone = studentDto.Phone.Trim();
            var DateOfBirth = studentDto.DateOfBirth;
            var Gender = studentDto.Gender.Trim();
            var Address = studentDto.Address.Trim();
            var CourseId = studentDto.CourseId;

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
