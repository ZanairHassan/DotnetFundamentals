using AuthenticationAutherizationAPI.Data;
using AuthenticationAutherizationAPI.DTOs.Courses;
using AuthenticationAutherizationAPI.DTOs.Students;
using AuthenticationAutherizationAPI.Models;
using AuthenticationAutherizationAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationAutherizationAPI.Services.Implementations;

public class CourseService : ICourseService
{
    private readonly ApplicationDbContext _context;

    public CourseService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CourseResponse> CreateOnlineAsync(
        CreateOnlineCourseRequest request)
    {
        var course = new OnlineCourse
        {
            Title = request.Title.Trim(),
            Credits = request.Credits,
            PlatformName = request.PlatformName.Trim(),
            MeetingLink = request.MeetingLink.Trim()
        };

        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        return MapCourse(course);
    }

    public async Task<CourseResponse> CreateOnCampusAsync(
        CreateOnCampusCourseRequest request)
    {
        var course = new OnCampusCourse
        {
            Title = request.Title.Trim(),
            Credits = request.Credits,
            RoomNumber = request.RoomNumber.Trim(),
            BuildingName = request.BuildingName.Trim()
        };

        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        return MapCourse(course);
    }

    public async Task<List<CourseResponse>> GetAllAsync()
    {
        var courses = await _context.Courses
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync();

        return courses.Select(MapCourse).ToList();
    }

    public async Task<CourseResponse?> GetByIdAsync(int id)
    {
        var course = await _context.Courses
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        return course is null ? null : MapCourse(course);
    }

    public async Task<List<StudentResponse>> GetStudentsAsync(int courseId)
    {
        var courseExists = await _context.Courses
            .AnyAsync(c => c.Id == courseId);

        if (!courseExists)
        {
            throw new KeyNotFoundException("Course not found.");
        }

        return await _context.StudentCourses
            .AsNoTracking()
            .Where(sc => sc.CourseId == courseId)
            .Select(sc => new StudentResponse
            {
                Id = sc.Student.Id,
                FullName = sc.Student.FullName,
                Email = sc.Student.Email
            })
            .OrderBy(s => s.Id)
            .ToListAsync();
    }

    private static CourseResponse MapCourse(Course course)
    {
        var response = new CourseResponse
        {
            Id = course.Id,
            Title = course.Title,
            Credits = course.Credits
        };

        switch (course)
        {
            case OnlineCourse onlineCourse:
                response.CourseType = "Online";
                response.PlatformName = onlineCourse.PlatformName;
                response.MeetingLink = onlineCourse.MeetingLink;
                break;

            case OnCampusCourse onCampusCourse:
                response.CourseType = "OnCampus";
                response.RoomNumber = onCampusCourse.RoomNumber;
                response.BuildingName = onCampusCourse.BuildingName;
                break;

            default:
                response.CourseType = "Unknown";
                break;
        }

        return response;
    }
}