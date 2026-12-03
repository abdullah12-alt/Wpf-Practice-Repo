using StudentRegistration.Mvc.Models;
namespace StudentRegistration.Mvc.Services.Interfaces
{
    public interface ICourseService
    {
        Task<List<Course>> GetAllAsync();
        Task<Course?> GetByIdAsync(int id);
        Task<Course> CreateCourseAsync(Course course);
        Task EditCourseAsync(int id, Course course);
        Task DeleteCourseAsync(int id);
    }
}