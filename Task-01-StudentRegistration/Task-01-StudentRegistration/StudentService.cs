using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Microsoft.Data.SqlClient;

namespace Task_01_StudentRegistration
{
    public enum StudentField
    {
        FirstName,
        LastName,
        Email,
        PhoneNumber,
        DateOfBirth,
        Gender,
        Course,
        Address
    }
    public record ValidationError (StudentField Field, string Message);
    public class StudentServiceException : Exception
    {
        public StudentServiceException(string message) : base(message) { }
    }
    public class StudentValidationException : StudentServiceException
    {
        public List<ValidationError> ValidationErrors { get; }
        public StudentValidationException(List<ValidationError> validationErrors) : base("Please correct the highlighted fields.")
        {
            ValidationErrors = validationErrors;
        }
    }
    public class StudentService
    {
        private const string DbDownErrorMessage = "Cannot connect to the database. Please try again later.";
        private const string GenericErrorMessage = "An error occurred while processing your request. Please try again later.";
        private const string UniqueEmailErrorMessage = "A student with the same email already exists. Please use a different email.";
        private static List<ValidationError> Validate(Student s)
        {
            var errors = new List<ValidationError>();
            if (string.IsNullOrWhiteSpace(s.FirstName))
                errors.Add(new ValidationError(StudentField.FirstName, "First name is required."));
            if (string.IsNullOrWhiteSpace(s.LastName))
                errors.Add(new ValidationError(StudentField.LastName, "Last name is required."));
            if (string.IsNullOrWhiteSpace(s.Email))
                errors.Add(new ValidationError(StudentField.Email, "Email is required."));
            else if (!new EmailAddressAttribute().IsValid(s.Email))
                errors.Add(new ValidationError(StudentField.Email, "Invalid email format."));
            if (string.IsNullOrWhiteSpace(s.PhoneNumber))
                errors.Add(new ValidationError(StudentField.PhoneNumber, "Phone number is required."));
            if (s.DateOfBirth == default)
                errors.Add(new ValidationError(StudentField.DateOfBirth, "Date of birth is required."));
            else if (s.DateOfBirth > DateTime.Today)
                errors.Add(new ValidationError(StudentField.DateOfBirth, "Date of birth cannot be in the future."));
            if (string.IsNullOrWhiteSpace(s.Gender))
                errors.Add(new ValidationError(StudentField.Gender, "Gender is required."));
            if (string.IsNullOrWhiteSpace(s.Course))
                errors.Add(new ValidationError(StudentField.Course, "Course is required."));
            if (string.IsNullOrWhiteSpace(s.Address))
                errors.Add(new ValidationError(StudentField.Address, "Address is required."));
            return errors;
        }
        public async Task<Student> AddStudentAsync(Student student)
        {
            var errors = Validate(student);
            if (errors.Count > 0)
                throw new StudentValidationException(errors);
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
                System.Diagnostics.Debug.WriteLine(ex);
                throw new StudentServiceException(UniqueEmailErrorMessage);
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                throw new StudentServiceException(DbDownErrorMessage);
            }
            catch (DbUpdateException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                throw new StudentServiceException(DbDownErrorMessage);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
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