using System.ComponentModel.DataAnnotations;

namespace StudentRegistration.Api.DTOs.Course
{
    public class CourseCreateDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required, MaxLength(10)]
        public string Code { get; set; } = string.Empty;
        [Required]
        public int DurationMonths { get; set; }
    }
}
