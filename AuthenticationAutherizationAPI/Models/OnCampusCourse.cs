
namespace AuthenticationAutherizationAPI.Models;

public class OnCampusCourse : Course
{
    public string RoomNumber { get; set; } = string.Empty;

    public string BuildingName { get; set; } = string.Empty;
}