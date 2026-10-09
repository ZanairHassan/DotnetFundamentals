namespace AuthenticationAutherizationAPI.DTOs.Courses;

public class StudentCourseResponse
{
    public int CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public string CourseType { get; set; } = string.Empty;
    public DateTime EnrolledAt { get; set; }
    public decimal? Grade { get; set; }
}