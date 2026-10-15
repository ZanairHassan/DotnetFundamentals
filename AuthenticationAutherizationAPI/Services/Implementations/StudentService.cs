using AuthenticationAutherizationAPI.Data;
using AuthenticationAutherizationAPI.DTOs.Courses;
using AuthenticationAutherizationAPI.DTOs.Students;
using AuthenticationAutherizationAPI.Models;
using AuthenticationAutherizationAPI.Services.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using StackExchange.Profiling;

namespace AuthenticationAutherizationAPI.Services.Implementations;

public class StudentService : IStudentService
{
    private readonly ApplicationDbContext _context;

    public StudentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<StudentResponse> CreateAsync(
        CreateStudentRequest request)
    {
        var email = request.Email.Trim();

        var emailExists = await _context.Students
            .AnyAsync(s => s.Email == email);

        if (emailExists)
        {
            throw new InvalidOperationException(
                "A student with this email already exists.");
        }

        var student = new Student
        {
            FullName = request.FullName.Trim(),
            Email = email
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        return MapStudent(student);
    }

    public async Task<StudentResponse?> GetByIdAsync(int id)
    {
        using var step = MiniProfiler.Current? .Step("StudentService.GetByIdAsync");

        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        return student is null ? null : MapStudent(student);
    }

    public async Task<StudentResponse?> UpdateAsync(
        int id,
        UpdateStudentRequest request)
    {
        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student is null)
        {
            return null;
        }

        var email = request.Email.Trim();

        var emailExists = await _context.Students
            .AnyAsync(s => s.Id != id && s.Email == email);

        if (emailExists)
        {
            throw new InvalidOperationException(
                "Another student with this email already exists.");
        }

        student.FullName = request.FullName.Trim();
        student.Email = email;

        await _context.SaveChangesAsync();

        return MapStudent(student);
    }

    public async Task<List<StudentCourseResponse>> GetCoursesAsync(
        int studentId)
    {
        using var step = MiniProfiler.Current? .Step("StudentService.GetCoursesAsync");

        bool studentExists;

        using (MiniProfiler.Current?.Step("Check student exists"))
        {
            studentExists = await _context.Students.AnyAsync(s => s.Id == studentId);
        }

        if (!studentExists)
        {
            throw new KeyNotFoundException("Student not found.");
        }

        using var enrollmentsStep = MiniProfiler.Current?.Step("Load student course enrollments");

        var enrollments = await _context.StudentCourses
            .AsNoTracking()
            .Where(sc => sc.StudentId == studentId)
            .Select(sc => new
            {
                sc.CourseId,
                CourseTitle = sc.Course.Title,
                sc.EnrolledAt,
                sc.Grade,
                sc.Course
            })
            .ToListAsync();

        return enrollments.Select(sc => new StudentCourseResponse
        {
            CourseId = sc.CourseId,
            CourseTitle = sc.CourseTitle,
            CourseType = sc.Course switch
            {
                OnlineCourse => "Online",
                OnCampusCourse => "OnCampus",
                _ => "Unknown"
            },
            EnrolledAt = sc.EnrolledAt,
            Grade = sc.Grade
        }).ToList();
    }

    public async Task EnrollAsync(int studentId, int courseId)
    {
        var studentExists = await _context.Students
            .AnyAsync(s => s.Id == studentId);

        if (!studentExists)
        {
            throw new KeyNotFoundException("Student not found.");
        }

        var courseExists = await _context.Courses
            .AnyAsync(c => c.Id == courseId);

        if (!courseExists)
        {
            throw new KeyNotFoundException("Course not found.");
        }

        var alreadyEnrolled = await _context.StudentCourses
            .AnyAsync(sc =>
                sc.StudentId == studentId &&
                sc.CourseId == courseId);

        if (alreadyEnrolled)
        {
            throw new InvalidOperationException(
                "The student is already enrolled in this course.");
        }

        _context.StudentCourses.Add(new StudentCourse
        {
            StudentId = studentId,
            CourseId = courseId,
            EnrolledAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
    }

    public async Task<bool> RemoveCourseAsync(
        int studentId,
        int courseId)
    {
        var enrollment = await _context.StudentCourses
            .FirstOrDefaultAsync(sc =>
                sc.StudentId == studentId &&
                sc.CourseId == courseId);

        if (enrollment is null)
        {
            return false;
        }

        _context.StudentCourses.Remove(enrollment);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<StudentsByCourseResponse>> GetStudentsByCourseAsync(int courseId)
    {
        var courseIdParameter = new SqlParameter("@CourseId", courseId);

        var result = await _context.Database
            .SqlQueryRaw<StudentsByCourseResponse>(
                "EXEC dbo.sp_GetStudentsByCourse @CourseId",
                courseIdParameter)
            .ToListAsync();
        return result;
    }

    public async Task<StudentResponse?> GetByEmailRawSqlAsync(string email)
    {
        var emailParameter = new SqlParameter("@Email", email.Trim());

        var result = await _context.Database
           .SqlQueryRaw<StudentResponse>(
               """
            SELECT Id, FullName, Email
            FROM dbo.Students
            WHERE Email = @Email
            """,
               emailParameter)
           .FirstOrDefaultAsync();
        return result;
    }

    private static StudentResponse MapStudent(Student student)
    {
        return new StudentResponse
        {
            Id = student.Id,
            FullName = student.FullName,
            Email = student.Email
        };
    }
}