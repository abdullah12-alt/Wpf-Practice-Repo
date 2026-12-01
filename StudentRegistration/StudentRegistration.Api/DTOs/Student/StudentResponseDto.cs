namespace StudentRegistration.Api.DTOs.Student
{
    public class StudentResponseDto
    {
        private DateTime _enrollmentDate;
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public DateTime EnrollmentDate { get => _enrollmentDate; set => _enrollmentDate = DateTime.SpecifyKind(value, DateTimeKind.Utc); }
    }
}
