using AuthenticationAutherizationAPI.DTOs.Courses;
using AuthenticationAutherizationAPI.DTOs.Students;

namespace AuthenticationAutherizationAPI.Services.Interfaces;

public interface ICourseService
{
    Task<CourseResponse> CreateOnlineAsync(
        CreateOnlineCourseRequest request);

    Task<CourseResponse> CreateOnCampusAsync(
        CreateOnCampusCourseRequest request);

    Task<List<CourseResponse>> GetAllAsync();

    Task<CourseResponse?> GetByIdAsync(int id);

    Task<List<StudentResponse>> GetStudentsAsync(int courseId);
}