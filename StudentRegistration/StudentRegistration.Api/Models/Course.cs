namespace StudentRegistration.Api.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public int DurationMonths { get; set; }
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
