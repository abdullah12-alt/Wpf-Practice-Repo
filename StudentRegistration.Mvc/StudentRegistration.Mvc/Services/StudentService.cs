using Microsoft.Data.SqlClient;
using StudentRegistration.Mvc.Models;
using StudentRegistration.Mvc.Services.Interfaces;
using StudentRegistration.Mvc.Exceptions;
using System.Data;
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
                CourseName = reader.GetString(reader.GetOrdinal("CourseName")),
                EnrollmentDate = reader.GetDateTime(reader.GetOrdinal("EnrollmentDate")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
            };
        }
        public async Task<Student> CreateStudentAsync(Student student)
        {
            student.FirstName = student.FirstName.Trim();
            student.LastName = student.LastName.Trim();
            student.Email = student.Email.Trim();
            student.Phone = string.IsNullOrWhiteSpace(student.Phone) ? null : student.Phone.Trim();
            student.Address = string.IsNullOrWhiteSpace(student.Address) ? null : student.Address.Trim();

            const string sql = """
                INSERT INTO Students (FirstName, LastName, Email, Phone, Address, DateOfBirth, Gender, CourseId)
                OUTPUT INSERTED.Id 
                VALUES (@FirstName, @LastName, @Email, @Phone, @Address, @DateOfBirth, @Gender, @CourseId)
                """;
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@FirstName", student.FirstName);
            command.Parameters.AddWithValue("@LastName", student.LastName);
            command.Parameters.AddWithValue("@Email", student.Email);
            command.Parameters.AddWithValue("@Phone", (object?)student.Phone ?? DBNull.Value);
            command.Parameters.AddWithValue("@Address", (object?)student.Address ?? DBNull.Value);
            command.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = student.DateOfBirth;
            command.Parameters.AddWithValue("@Gender", student.Gender);
            command.Parameters.AddWithValue("@CourseId", student.CourseId);
            await connection.OpenAsync();
            try
            {
                student.Id = (int)(await command.ExecuteScalarAsync())!;
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601) // Unique constraint violation
            {
                throw new ConflictException("Email", "A student with this email already exists.");
            }
            catch (SqlException ex) when (ex.Number == 547) // Foreign key violation
            {
                throw new ConflictException("CourseId", "The selected course does not exist.");
            }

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
            int rowsAffected = await command.ExecuteNonQueryAsync();
            if (rowsAffected == 0)
            {
                throw new NotFoundException($"Student with Id {id} not found or already inactive.");
            }
        }

        public async Task EditStudentAsync(int id, Student student)
        {
            student.FirstName = student.FirstName.Trim();
            student.LastName = student.LastName.Trim();
            student.Email = student.Email.Trim();
            student.Phone = string.IsNullOrWhiteSpace(student.Phone) ? null : student.Phone.Trim();
            student.Address = string.IsNullOrWhiteSpace(student.Address) ? null : student.Address.Trim();
            const string sql = """
                UPDATE Students
                SET FirstName = @FirstName, LastName = @LastName, Email = @Email, Phone = @Phone, Address = @Address, DateOfBirth = @DateOfBirth, Gender = @Gender, CourseId = @CourseId, IsActive = @IsActive
                WHERE Id = @Id AND s.IsActive = 1 
                """;
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);
            command.Parameters.AddWithValue("@FirstName", student.FirstName);
            command.Parameters.AddWithValue("@LastName", student.LastName);
            command.Parameters.AddWithValue("@Email", student.Email);
            command.Parameters.AddWithValue("@Phone", (object?)student.Phone ?? DBNull.Value);
            command.Parameters.AddWithValue("@Address", (object?)student.Address ?? DBNull.Value);
            command.Parameters.AddWithValue("@DateOfBirth", (object?)student.DateOfBirth ?? DBNull.Value);
            command.Parameters.AddWithValue("@Gender", student.Gender);
            command.Parameters.AddWithValue("@CourseId", student.CourseId);
            await connection.OpenAsync();
            int rowsAffected;
            try
            {
                rowsAffected = await command.ExecuteNonQueryAsync();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601) // Unique constraint violation
            {
                throw new ConflictException("Email", "A student with this email already exists.");
            }
            catch (SqlException ex) when (ex.Number == 547) // Foreign key violation
            {
                throw new ConflictException("CourseId", "The specified course does not exist.");
            }
            if (rowsAffected == 0)
            {
                throw new NotFoundException($"Student with Id {id} not found or already inactive.");
            }
        }

        public async Task<List<Student>> GetAllAsync(string? search, int? courseId)
        {
            const string sql = """
                SELECT s.Id, s.FirstName, s.LastName, s.Email, s.Phone, s.Address, s.DateOfBirth, s.Gender, s.CourseId, c.Name AS CourseName, s.EnrollmentDate, s.IsActive
                FROM Students s
                INNER JOIN Courses c ON s.CourseId = c.Id
                WHERE s.IsActive = 1
                AND (@CourseId IS NULL OR s.CourseId = @CourseId)
                AND (@Search is NULL OR s.FirstName LIKE '%' + @Search + '%' 
                OR s.LastName LIKE '%' + @Search + '%' 
                OR s.Email LIKE '%' + @Search + '%'
                ORDER BY s.FirstName, s.LastName
                """;
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@CourseId", SqlDbType.Int).Value = (object?)courseId ?? DBNull.Value;
            command.Parameters.AddWithValue("@Search", SqlDbType.NVarChar).Value = string.IsNullOrWhiteSpace(search) ? DBNull.Value : search.Trim();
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
                SELECT s.Id, s.FirstName, s.LastName, s.Email, s.Phone, s.Address, s.DateOfBirth, s.Gender, s.CourseId, c.Name AS CourseName, s.EnrollmentDate, s.IsActive
                FROM Students s
                INNER JOIN Courses c ON s.CourseId = c.Id
                WHERE s.Id = @Id AND s.IsActive = 1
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
