namespace AuthenticationAutherizationAPI.DTOs.Courses;

public class CourseResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Credits { get; set; }
    public string CourseType { get; set; } = string.Empty;

    public string? PlatformName { get; set; }
    public string? MeetingLink { get; set; }

    public string? RoomNumber { get; set; }
    public string? BuildingName { get; set; }
}