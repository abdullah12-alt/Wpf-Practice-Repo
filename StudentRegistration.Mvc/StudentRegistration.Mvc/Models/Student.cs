using System.ComponentModel.DataAnnotations;

namespace StudentRegistration.Mvc.Models
{
    public class Student
    {
        public int Id { get; set; }
        [Required, StringLength(50)]
        public string FirstName { get; set; } = string.Empty;
        [Required, StringLength(50)]
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";
        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = string.Empty;
        [StringLength(15)]
        public string Phone { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        [Required, StringLength(10)]
        public string Gender { get; set; } = string.Empty;
        [StringLength(200)]
        public string Address { get; set; } = string.Empty;
        [Required]
        public int CourseId { get; set; }
        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}
