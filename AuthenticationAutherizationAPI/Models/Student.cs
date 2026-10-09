
namespace AuthenticationAutherizationAPI.Models;

public class Student
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public ICollection<StudentCourse> StudentCourses { get; set; }
        = new List<StudentCourse>();
}