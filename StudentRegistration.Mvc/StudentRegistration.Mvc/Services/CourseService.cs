using Microsoft.Data.SqlClient;
using StudentRegistration.Mvc.Models;
using StudentRegistration.Mvc.Services.Interfaces;
using StudentRegistration.Mvc.Exceptions;

namespace StudentRegistration.Mvc.Services
{
    public class CourseService : ICourseService
    {
        private readonly string _connectionString;
        public CourseService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not found.");
        }
        private static Course MapCourse(SqlDataReader reader) => new Course
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Name = reader.GetString(reader.GetOrdinal("Name")),
            Code = reader.GetString(reader.GetOrdinal("Code")),
            DurationMonths = reader.GetInt32(reader.GetOrdinal("DurationMonths")),
            StudentCount = reader.GetInt32(reader.GetOrdinal("StudentCount"))
        };  
        public async Task<Course> CreateCourseAsync(Course course)
        {
            course.Name = course.Name.Trim();
            course.Code = course.Code.Trim();
            const string sql = """
                INSERT INTO Courses (Name, Code, DurationMonths) 
                OUTPUT INSERTED.Id 
                VALUES (@Name, @Code, @DurationMonths)
                """;
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Name", course.Name);
            command.Parameters.AddWithValue("@Code", course.Code);
            command.Parameters.AddWithValue("@DurationMonths", course.DurationMonths);
            await connection.OpenAsync();
            try
            {
                course.Id = (int)(await command.ExecuteScalarAsync())!;
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                throw new ConflictException("", "A course with this name or code already exists.");
            }
            course.StudentCount = 0; // New course will have no students enrolled initially
            return course;
        }

        public async Task DeleteCourseAsync(int id)
        {
            const string sql = """
                DELETE FROM Courses 
                WHERE Id = @Id
                """;
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            await connection.OpenAsync();
            int rowsAffected;
            try
            {
                rowsAffected = await command.ExecuteNonQueryAsync();
            }
            catch (SqlException ex) when (ex.Number == 547) // Foreign key violation
            {
                throw new ConflictException("Student already enrolled.", "Cannot delete course with enrolled students.");
            }
            if (rowsAffected == 0)
            {
                throw new NotFoundException($"Course with Id {id} not found.");
            }
        }

        public async Task EditCourseAsync(int id, Course course)
        {
            course.Name = course.Name.Trim();
            course.Code = course.Code.Trim();
            const string sql = """
                UPDATE Courses 
                SET Name = @Name, Code = @Code, DurationMonths = @DurationMonths 
                WHERE Id = @Id
                """;
                
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            command.Parameters.AddWithValue("@Name", course.Name);
            command.Parameters.AddWithValue("@Code", course.Code);
            command.Parameters.AddWithValue("@DurationMonths", course.DurationMonths);
            await connection.OpenAsync();
            int rowsAffected;
            try
            {
                rowsAffected = await command.ExecuteNonQueryAsync();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                throw new ConflictException("", "A course with this name or code already exists.");
            }
            if (rowsAffected == 0)
            {
                throw new NotFoundException($"Course with Id {id} not found.");
            }
        }

        public async Task<List<Course>> GetAllAsync()
        {
            const string sql = """
                SELECT c.Id, c.Name, c.Code, c.DurationMonths, 
                COUNT(s.Id) AS StudentCount
                FROM Courses c
                LEFT JOIN Students s ON c.Id = s.CourseId
                GROUP BY c.Id, c.Name, c.Code, c.DurationMonths
                ORDER BY c.Name
                """;
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();
            var courses = new List<Course>();
            while (await reader.ReadAsync())
            {
                courses.Add(MapCourse(reader));
            }
            return courses;
        }

        public async Task<Course?> GetByIdAsync(int id)
        {
            const string sql = """
                SELECT c.Id, c.Name, c.Code, c.DurationMonths, 
                COUNT(s.Id) AS StudentCount 
                FROM Courses c 
                LEFT JOIN Students s ON c.Id = s.CourseId
                WHERE c.Id = @Id 
                GROUP BY c.Id, c.Name, c.Code, c.DurationMonths
                """;
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();
            return await reader.ReadAsync() ? MapCourse(reader) : null;
        }
    }
}
