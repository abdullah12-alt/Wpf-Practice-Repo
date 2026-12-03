using StudentRegistration.Mvc.Models;
namespace StudentRegistration.Mvc.Services.Interfaces
{
    public interface ICourseService
    {
        Task<List<Course>> GetAllAsync();
        Task<Course?> GetByIdAsync(int id);
        Task AddAsync(Course course);
        Task EditAsync(Course course);
        Task DeleteAsync(int id);
    }
}