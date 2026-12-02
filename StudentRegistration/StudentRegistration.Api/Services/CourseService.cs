using Microsoft.EntityFrameworkCore;
using StudentRegistration.Api.Data;
using StudentRegistration.Api.DTOs.Course;
using StudentRegistration.Api.Models;
using StudentRegistration.Api.Services.Interfaces;
using StudentRegistration.Api.Middleware;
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
        public async Task<CourseResponseDto> CreateCourseAsync(CourseCreateDto courseDto)
        {
            var name = courseDto.Name.Trim();
            var code = courseDto.Code.Trim();
            if (await _context.Courses.AnyAsync(c => c.Name == name))
            {
                throw new ExceptionMiddleware.ConflictException("A course with this name already exists.");
            }
            if (await _context.Courses.AnyAsync(c => c.Code == code))
            {
                throw new ExceptionMiddleware.ConflictException("A course with this code already exists.");
            }
            var course = new Course
            {
                Name = name,
                Code = code,
                DurationMonths = courseDto.DurationMonths
            };
            try
            {
                _context.Courses.Add(course);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while creating course.", ex);
            }
            return await _context.Courses.AsNoTracking().Where(c => c.Id == course.Id).Select(CourseToDto).FirstAsync();
        }

        public async Task DeleteCourseAsync(int id)
        {
            var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == id) ?? throw new ExceptionMiddleware.NotFoundException($"Course with id {id} was not found.");
            if (await _context.Students.AnyAsync(s => s.CourseId == id))
            {
                throw new ExceptionMiddleware.ConflictException("Cannot delete a course that has students enrolled.");
            }
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
        }

        public async Task<List<CourseResponseDto>> GetAllAsync()
        {
            return await _context.Courses.AsNoTracking().OrderBy(c => c.Name).Select(CourseToDto).ToListAsync();
        }

        public async Task<CourseResponseDto> GetCourseByIdAsync(int id)
        {
            return await _context.Courses.AsNoTracking().Where(c => c.Id == id).Select(CourseToDto).FirstOrDefaultAsync() ?? throw new ExceptionMiddleware.NotFoundException($"Course with id {id} was not found.");
        }
    }
}
