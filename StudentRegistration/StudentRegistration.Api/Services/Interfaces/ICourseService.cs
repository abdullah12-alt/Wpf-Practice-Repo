using StudentRegistration.Api.DTOs.Course;
namespace StudentRegistration.Api.Services.Interfaces
{
    public interface ICourseService
    {
        Task<List<CourseResponseDto>> GetAllAsync(); // returns an empty list if there are no courses
        Task<CourseResponseDto> GetCourseByIdAsync(int id); // throws NotFoundException if course not found
        Task<CourseResponseDto> CreateCourseAsync(CourseCreateDto courseDto); // throws ConflictException if course with same code already exists
        Task DeleteCourseAsync(int id); // throws NotFoundException if course not found and ConflictException if course has students enrolled
    }
}
