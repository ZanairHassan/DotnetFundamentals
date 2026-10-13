
namespace AuthenticationAutherizationAPI.DTOs.Students;

public class StudentsByCourseResponse
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public int CourseId { get; set; }

    public DateTime EnrolledAt { get; set; }

    public decimal? Grade { get; set; }
}