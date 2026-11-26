using Task_01_StudentRegistration;
using Xunit;

public class StudentServiceValidationTests
{
    private static Student ValidStudent() => new()
    {
        FirstName = "Michael",
        LastName = "Jordan",
        Email = "michaeljordan@mj.com",
        PhoneNumber = "0123456789",
        DateOfBirth = new DateTime(1970, 1, 1),
        Gender = "Male",
        Course = "Basketball",
        Address = "1 GOAT Street"
    };

    public static IEnumerable<object[]> InvalidStudents => new[]
    {
        new object[] { (Action<Student>)(s => s.FirstName = ""), "First name is required." },
        new object[] { (Action<Student>)(s => s.LastName = " "), "Last name is required." },
        new object[] { (Action<Student>)(s => s.Email = ""), "Email is required." },
        new object[] { (Action<Student>)(s => s.Email = "abc"), "Invalid email format." },
        new object[] { (Action<Student>)(s => s.PhoneNumber = ""), "Phone number is required." },
        new object[] { (Action<Student>)(s => s.DateOfBirth = default), "Date of birth is required." },
        new object[] { (Action<Student>)(s => s.DateOfBirth = DateTime.Today.AddDays(1)), "Date of birth cannot be in the future." },
        new object[] { (Action<Student>)(s => s.Gender = ""), "Gender is required." },
        new object[] { (Action<Student>)(s => s.Course = ""), "Course is required." },
        new object[] { (Action<Student>)(s => s.Address = ""), "Address is required." },
    };

    [Theory]
    [MemberData(nameof(InvalidStudents))]
    public async Task AddStudent_InvalidInput_ThrowsFriendlyError(Action<Student> breakIt, string expected)
    {
        var student = ValidStudent();
        breakIt(student);

        var ex = await Assert.ThrowsAsync<StudentValidationException>(
            () => new StudentService().AddStudentAsync(student));

        var error = Assert.Single(ex.ValidationErrors);
        Assert.Equal(expected, error.Message);
    }
}