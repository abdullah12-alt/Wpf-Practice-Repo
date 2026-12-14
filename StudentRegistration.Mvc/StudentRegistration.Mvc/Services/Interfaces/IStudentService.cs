using StudentRegistration.Mvc.Models;
namespace StudentRegistration.Mvc.Services.Interfaces
{
    public interface IStudentService
    {
        Task<List<Student>> GetAllAsync(string? search, int? courseId);
        Task<Student?> GetByIdAsync(int id);
        Task<Student> CreateStudentAsync(Student student);
        Task EditStudentAsync(int id, Student student);
        Task DeleteStudentAsync(int id);
    }
}
