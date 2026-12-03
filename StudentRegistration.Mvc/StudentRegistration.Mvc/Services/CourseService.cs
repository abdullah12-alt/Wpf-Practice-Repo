using StudentRegistration.Mvc.Models;
using StudentRegistration.Mvc.Services.Interfaces;
namespace StudentRegistration.Mvc.Services
{
    public class CourseService : ICourseService
    {
        public Task<Course> CreateCourseAsync(Course course)
        {
            throw new NotImplementedException();
        }

        public Task DeleteCourseAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task EditCourseAsync(int id, Course course)
        {
            throw new NotImplementedException();
        }

        public Task<List<Course>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Course> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
