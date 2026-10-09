using System.ComponentModel.DataAnnotations;

namespace AuthenticationAutherizationAPI.DTOs.Courses;

public class EnrollStudentRequest
{
    [Range(1, int.MaxValue)]
    public int CourseId { get; set; }
}