using Microsoft.EntityFrameworkCore;
using StudentRegistration.Api.Data;
using StudentRegistration.Api.DTOs.Course;
using StudentRegistration.Api.Models;
using StudentRegistration.Api.Services.Interfaces;
using System.Linq.Expressions;

namespace StudentRegistration.Api.Services
{
    public class CourseService : ICourseService
    {
        private readonly AppDbContext _context;
        private static readonly Expression<Func<Course, CourseResponseDto>> CourseToDto = c => new CourseResponseDto
        {
            Id = c.Id,
            Name = c.Name,
            Code = c.Code,
            DurationMonths = c.DurationMonths,
            StudentCount = c.Students.Count(s => s.IsActive)
        };
        public CourseService(AppDbContext context)
        {
            _context = context;
        }
        public Task<CourseResponseDto> CreateCourseAsync(CourseCreateDto courseDto)
        {
            throw new NotImplementedException();
        }

        public async Task DeleteCourseAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<CourseResponseDto>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<CourseResponseDto> GetCourseByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
