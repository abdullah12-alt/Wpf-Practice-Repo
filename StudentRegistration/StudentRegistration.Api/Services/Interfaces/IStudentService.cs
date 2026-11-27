using StudentRegistration.Api.DTOs.Student;
namespace StudentRegistration.Api.Services.Interfaces
{
    public interface IStudentService
    {
        Task<List<StudentResponseDto>> GetAllAsync(string? search, int? courseId, string? sortBy, string? sortOrder);
        Task<StudentResponseDto> GetStudentByIdAsync(int id);
        Task<StudentResponseDto> CreateStudentAsync(StudentCreateDto studentDto);
        Task UpdateStudentAsync(int id, StudentUpdateDto studentDto);
        Task DeleteStudentAsync(int id);
        Task<List<StudentResponseDto>> GetStudentsByCourseIdAsync(int courseId);
    }
}
