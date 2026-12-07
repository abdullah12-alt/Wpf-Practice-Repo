using StudentRegistration.Mvc.Services;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace StudentRegistration.Mvc.Models
{
    public class Course
    {
        public int Id { get; set; }
        [Required, StringLength(100)]
        [DisplayName("Course Name")]
        public string Name { get; set; } = string.Empty;
        [Required, StringLength(20)]
        [DisplayName("Course Code")]
        public string Code { get; set; } = string.Empty;
        [Required]
        [DisplayName("Duration (Months)")]
        public int DurationMonths { get; set; }
        [DisplayName("Students Enrolled")]
        public int StudentCount { get; set; }
    }
}
