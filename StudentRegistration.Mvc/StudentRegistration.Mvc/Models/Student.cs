using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace StudentRegistration.Mvc.Models
{
    public class Student
    {
        public int Id { get; set; }
        [Required, StringLength(50)]
        [DisplayName("First Name")]
        public string FirstName { get; set; } = string.Empty;
        [Required, StringLength(50)]
        [DisplayName("Last Name")]
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";
        [Required, EmailAddress, StringLength(100)]
        [DisplayName("Email Address")]
        public string Email { get; set; } = string.Empty;
        [StringLength(15)]
        [DisplayName("Phone Number")]
        public string? Phone { get; set; } = string.Empty;
        [DisplayName("Date of Birth")]
        [MinimumAge(16)]
        public DateOnly DateOfBirth { get; set; }
        [Required, StringLength(10)]
        [DisplayName("Gender")]
        public string Gender { get; set; } = string.Empty;
        [StringLength(200)]
        [DisplayName("Address")]
        public string? Address { get; set; } = string.Empty;
        public int CourseId { get; set; }
        [DisplayName("Course Name")]
        public string? CourseName { get; set; }
        [DisplayName("Enrollment Date")]
        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}
