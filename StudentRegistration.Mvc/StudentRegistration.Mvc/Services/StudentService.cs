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
        private static Student MapStudent(SqlDataReader reader)
        {
            int phoneIndex = reader.GetOrdinal("Phone");
            int addressIndex = reader.GetOrdinal("Address");
            return new Student
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                LastName = reader.GetString(reader.GetOrdinal("LastName")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                Phone = reader.IsDBNull(phoneIndex) ? null : reader.GetString(phoneIndex),
                Address = reader.IsDBNull(addressIndex) ? null : reader.GetString(addressIndex),
                DateOfBirth = DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("DateOfBirth"))),
                Gender = reader.GetString(reader.GetOrdinal("Gender")),
                CourseId = reader.GetInt32(reader.GetOrdinal("CourseId")),
                EnrollmentDate = reader.GetDateTime(reader.GetOrdinal("EnrollmentDate")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
            };
        }
        public async Task<Student> CreateStudentAsync(Student student)
        {
            student.FirstName = student.FirstName.Trim();
            student.LastName = student.LastName.Trim();
            const string sql = """
                INSERT INTO Students (FirstName, LastName, Email, Phone, Address, DateOfBirth, Gender, CourseId, EnrollmentDate, IsActive)
                OUTPUT INSERTED.Id 
                VALUES (@FirstName, @LastName, @Email, @Phone, @Address, @DateOfBirth, @Gender, @CourseId, @EnrollmentDate, @IsActive)
                """;
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@FirstName", student.FirstName);
            command.Parameters.AddWithValue("@LastName", student.LastName);
            command.Parameters.AddWithValue("@Email", student.Email);
            command.Parameters.AddWithValue("@Phone", student.Phone);
            command.Parameters.AddWithValue("@Address", student.Address);
            command.Parameters.AddWithValue("@DateOfBirth", student.DateOfBirth);
            command.Parameters.AddWithValue("@Gender", student.Gender);
            command.Parameters.AddWithValue("@CourseId", student.CourseId);
            command.Parameters.AddWithValue("@EnrollmentDate", student.EnrollmentDate);
            command.Parameters.AddWithValue("@IsActive", student.IsActive);
            await connection.OpenAsync();
            student.Id = (int)(await command.ExecuteScalarAsync())!;
            student.IsActive = true; // New student will be active by default
            return student;
        }

        public async Task DeleteStudentAsync(int id)
        {
            const string sql = """
                UPDATE Students 
                SET IsActive = 0
                WHERE Id = @Id AND IsActive = 1
                """;
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            await connection.OpenAsync();
            try {
                await command.ExecuteNonQueryAsync();
            }
            catch (SqlException ex) when (ex.Number == 547) // Foreign key violation
            {
                throw new InvalidOperationException("Cannot delete the student because they are enrolled in a course.", ex);
            }
        }

        public async Task EditStudentAsync(int id, Student student)
        {
            const string sql = """
                SELECT s.Id, s.FirstName, s.LastName, s.Email, s.Phone, s.Address, s.DateOfBirth, s.Gender, s.CourseId, s.IsActive, c.Name AS CourseName
                FROM Students s
                INNER JOIN Courses c ON s.CourseId = c.Id
                WHERE s.Id = @Id AND s.IsActive = 1 
                """;
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            command.Parameters.AddWithValue("@FirstName", student.FirstName);
            command.Parameters.AddWithValue("@LastName", student.LastName);
            command.Parameters.AddWithValue("@Email", student.Email);
            command.Parameters.AddWithValue("@Phone", student.Phone);
            command.Parameters.AddWithValue("@Address", student.Address);
            command.Parameters.AddWithValue("@DateOfBirth", student.DateOfBirth);
            command.Parameters.AddWithValue("@Gender", student.Gender);
            command.Parameters.AddWithValue("@CourseId", student.CourseId);
            command.Parameters.AddWithValue("@IsActive", student.IsActive); // add the ability to undo the soft delete by updating the IsActive field
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }

        public async Task<List<Student>> GetAllAsync()
        {
            const string sql = """
                SELECT Id, FirstName, LastName, Gender, CourseId 
                FROM Students
                WHERE IsActive = 1
                """;
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();
            var students = new List<Student>();
            while (await reader.ReadAsync())
            {
                students.Add(MapStudent(reader));
            }
            return students;
        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            const string sql = """
                SELECT Id, FirstName, LastName, Gender, CourseId 
                FROM Students
                WHERE Id = @Id AND IsActive = 1
                """;
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            
            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();
            return await reader.ReadAsync() ? MapStudent(reader) : null;
        }
    }
}
