using AuthenticationAutherizationAPI.Validation;
using System.ComponentModel.DataAnnotations;

namespace AuthenticationAutherizationAPI.DTOs.Courses;

public class CreateOnCampusCourseRequest
{
    [Required(ErrorMessage = "Course title is required.")]
    [NotWhitespace]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Range(1, 100)]
    public int Credits { get; set; }

    [Required]
    [StringLength(50)]
    public string RoomNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string BuildingName { get; set; } = string.Empty;
}