using StudentRegistration.Api.DTOs.Course;
namespace StudentRegistration.Api.Services.Interfaces
{
    public interface ICourseService
    {
        Task<List<CourseResponseDto>> GetAllAsync();
        Task<CourseResponseDto> GetCourseByIdAsync(int id);
        Task<CourseResponseDto> CreateCourseAsync(CourseCreateDto courseDto);
        Task DeleteCourseAsync(int id);
    }
}
