using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Microsoft.Data.SqlClient;

namespace Task_01_StudentRegistration
{
    public class StudentServiceException : Exception
    {
        public StudentServiceException(string message) : base(message) { }
    }
    public class StudentService
    {
        private const string DbDownErrorMessage = "Cannot connect to the database. Please try again later.";
        private const string GenericErrorMessage = "An error occurred while processing your request. Please try again later.";
        private const string UniqueEmailErrorMessage = "A student with the same email already exists. Please use a different email.";
        private static string? Validate(Student s)
        {
            if (string.IsNullOrWhiteSpace(s.FirstName))
                return "First name is required.";
            if (string.IsNullOrWhiteSpace(s.LastName))
                return "Last name is required.";
            if (string.IsNullOrWhiteSpace(s.Email))
                return "Email is required.";
            if (!new EmailAddressAttribute().IsValid(s.Email))
                return "Invalid email format.";
            if (string.IsNullOrWhiteSpace(s.PhoneNumber))
                return "Phone number is required.";
            if (s.DateOfBirth == default)
                return "Date of birth is required.";
            if (s.DateOfBirth > DateTime.Today)
                return "Date of birth cannot be in the future.";
            if (string.IsNullOrWhiteSpace(s.Gender))
                return "Gender is required.";
            if (string.IsNullOrWhiteSpace(s.Course))
                return "Course is required.";
            if (string.IsNullOrWhiteSpace(s.Address))
                return "Address is required.";
            return null;
        }
        public async Task<Student> AddStudentAsync(Student student)
        {
            var error = Validate(student);
            if (error != null)
                throw new StudentServiceException(error);
            student.FirstName = student.FirstName.Trim();
            student.LastName = student.LastName.Trim();
            student.Email = student.Email.Trim().ToLowerInvariant();
            student.PhoneNumber = student.PhoneNumber.Trim();
            student.Gender = student.Gender.Trim();
            student.Course = student.Course.Trim();
            student.Address = student.Address.Trim();

            try
            {
                using var context = new StudentContext();
                if (await context.Students.AnyAsync(s => s.Email == student.Email))
                {
                    throw new StudentServiceException(UniqueEmailErrorMessage);
                }
                context.Students.Add(student);
                await context.SaveChangesAsync();
                return student;
            }
            catch (StudentServiceException)
            {
                throw;
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627})
            {
                throw new StudentServiceException(UniqueEmailErrorMessage);
            }
            catch (SqlException)
            {
                throw new StudentServiceException(DbDownErrorMessage);
            }
            catch (DbUpdateException)
            {
                throw new StudentServiceException(DbDownErrorMessage);
            }
            catch (Exception)
            {
                throw new StudentServiceException(GenericErrorMessage);
            }
        }
        public async Task<List<Student>> GetAllStudentsAsync()
        {
            try
            {
                using var context = new StudentContext();
                return await context.Students.OrderBy(s => s.Id).ToListAsync();
            }
            catch (SqlException)
            {
                throw new StudentServiceException(DbDownErrorMessage);
            }
            catch (Exception)
            {
                throw new StudentServiceException(GenericErrorMessage);
            }
        }
    }
}