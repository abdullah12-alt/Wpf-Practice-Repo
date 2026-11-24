using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Task_01_StudentRegistration
{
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
            if (s.DateOfBirth > DateTime.Now)
                return "Date of birth cannot be in the future.";
            if (string.IsNullOrWhiteSpace(s.Gender))
                return "Gender is required.";
            if (string.IsNullOrWhiteSpace(s.Course))
                return "Course is required.";
            if (string.IsNullOrWhiteSpace(s.Address))
                return "Address is required.";
            return null;
        }
    }
}