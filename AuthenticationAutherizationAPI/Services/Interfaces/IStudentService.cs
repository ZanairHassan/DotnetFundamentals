using AuthenticationAutherizationAPI.DTOs.Courses;
using AuthenticationAutherizationAPI.DTOs.Students;

namespace AuthenticationAutherizationAPI.Services.Interfaces;

public interface IStudentService
{
    Task<StudentResponse> CreateAsync(CreateStudentRequest request);

    Task<StudentResponse?> GetByIdAsync(int id);

    Task<StudentResponse?> UpdateAsync(
        int id,
        UpdateStudentRequest request);

    Task<List<StudentCourseResponse>> GetCoursesAsync(int studentId);

    Task EnrollAsync(int studentId, int courseId);

    Task<bool> RemoveCourseAsync(int studentId, int courseId);

    Task<List<StudentsByCourseResponse>> GetStudentsByCourseAsync(int courseId);

    Task<StudentResponse?> GetByEmailRawSqlAsync(string email);
}