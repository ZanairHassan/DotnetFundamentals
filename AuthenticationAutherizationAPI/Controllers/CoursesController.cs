using AuthenticationAutherizationAPI.DTOs.Courses;
using AuthenticationAutherizationAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthenticationAutherizationAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOnly")]

public class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpPost("createOnline")]
    public async Task<IActionResult> CreateOnline(
        [FromBody] CreateOnlineCourseRequest request)
    {
        var course = await _courseService.CreateOnlineAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = course.Id },
            course);
    }

    [HttpPost("CreateOnCampus")]
    public async Task<IActionResult> CreateOnCampus(
        [FromBody] CreateOnCampusCourseRequest request)
    {
        var course = await _courseService.CreateOnCampusAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = course.Id },
            course);
    }

    [HttpGet("getCourses")]
    public async Task<IActionResult> GetAll()
    {
        var courses = await _courseService.GetAllAsync();
        return Ok(courses);
    }

    [HttpGet("getCourse/{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var course = await _courseService.GetByIdAsync(id);

        if (course is null)
        {
            return NotFound(new { message = "Course not found." });
        }

        return Ok(course);
    }

    [HttpGet("{id:int}/students")]
    public async Task<IActionResult> GetStudents(int id)
    {
        try
        {
            var students = await _courseService.GetStudentsAsync(id);
            return Ok(students);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}