
namespace AuthenticationAutherizationAPI.Models;

public class OnlineCourse : Course
{
    public string PlatformName { get; set; } = string.Empty;

    public string MeetingLink { get; set; } = string.Empty;
}