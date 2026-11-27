using StudentRegistration.Api.DTOs.Student;
namespace StudentRegistration.Api.Services.Interfaces
{
    public interface IStudentService
    {
        Task<List<StudentResponseDto>> GetAllAsync(string? search, int? courseId, string? sortBy, string? sortOrder); // returns an empty list if there are no students
        Task<StudentResponseDto> GetStudentByIdAsync(int id); // throws NotFoundException if student not found
        Task<StudentResponseDto> CreateStudentAsync(StudentCreateDto studentDto); // throws ConflictException if student with same email already exists
        Task UpdateStudentAsync(int id, StudentUpdateDto studentDto); // throws NotFoundException if student not found and ConflictException if student with same email already exists
        Task DeleteStudentAsync(int id); // throws NotFoundException if student not found
        Task<List<StudentResponseDto>> GetStudentsByCourseIdAsync(int courseId); // throws NotFoundException if course not found
    }
}
