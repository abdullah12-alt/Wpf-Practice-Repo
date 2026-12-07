using Microsoft.Data.SqlClient;
using StudentRegistration.Mvc.Models;
using StudentRegistration.Mvc.Services.Interfaces;
namespace StudentRegistration.Mvc.Services
{
    public class StudentService : IStudentService
    {
        private readonly string _connectionString;
        public StudentService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not found.");
        }
        private static Student MapStudent(SqlDataReader reader) => new Student
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
            LastName = reader.GetString(reader.GetOrdinal("LastName")),
            Gender = reader.GetString(reader.GetOrdinal("Gender")),
            CourseId = reader.GetInt32(reader.GetOrdinal("CourseId")),
            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
        };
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
