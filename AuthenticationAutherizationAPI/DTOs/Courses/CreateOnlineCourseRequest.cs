using System.ComponentModel.DataAnnotations;

namespace AuthenticationAutherizationAPI.DTOs.Courses;

public class CreateOnlineCourseRequest
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Range(1, 100)]
    public int Credits { get; set; }

    [Required]
    [StringLength(100)]
    public string PlatformName { get; set; } = string.Empty;

    [Required]
    [Url]
    [StringLength(500)]
    public string MeetingLink { get; set; } = string.Empty;
}