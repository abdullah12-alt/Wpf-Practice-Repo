using System.ComponentModel.DataAnnotations;

namespace StudentRegistration.Mvc.Models
{
    public class Course
    {
        public int Id { get; set; }
        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required, StringLength(20)]
        public string Code { get; set; } = string.Empty;
        [Required]
        public int DurationMonths { get; set; }
    }
}
