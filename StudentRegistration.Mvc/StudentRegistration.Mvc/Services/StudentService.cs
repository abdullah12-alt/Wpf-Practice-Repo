using StudentRegistration.Mvc.Models;
using StudentRegistration.Mvc.Services.Interfaces;
namespace StudentRegistration.Mvc.Services
{
    public class StudentService : IStudentService
    {
        public Task<Student> CreateStudentAsync(Student student)
        {
            throw new NotImplementedException();
        }

        public Task DeleteStudentAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task EditStudentAsync(int id, Student student)
        {
            throw new NotImplementedException();
        }

        public Task<List<Student>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Student> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
