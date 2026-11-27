namespace StudentRegistration.Api.DTOs.Course
{
    public class CourseResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public int DurationMonths { get; set; }
        public int StudentCount { get; set; }
    }
}
