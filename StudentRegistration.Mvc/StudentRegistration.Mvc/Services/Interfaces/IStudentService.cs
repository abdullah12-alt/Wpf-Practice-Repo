using StudentRegistration.Mvc.Models;
namespace StudentRegistration.Mvc.Services.Interfaces
{
    public interface IStudentService
    {
        Task<List<Student>> GetAllAsync();
        Task<Student?> GetByIdAsync(int id);
        Task<Student> CreateStudentAsync(Student student);
        Task EditStudentAsync(int id, Student student);
        Task DeleteStudentAsync(int id);
    }
}
