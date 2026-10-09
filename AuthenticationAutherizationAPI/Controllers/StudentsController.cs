using AuthenticationAutherizationAPI.DTOs.Students;
using AuthenticationAutherizationAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthenticationAutherizationAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(
        [FromBody] CreateStudentRequest request)
    {
        try
        {
            var student = await _studentService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = student.Id },
                student);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpGet("getStudent/{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var student = await _studentService.GetByIdAsync(id);

        if (student is null)
        {
            return NotFound(new { message = "Student not found." });
        }

        return Ok(student);
    }

    [HttpPut("update/{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateStudentRequest request)
    {
        try
        {
            var student = await _studentService.UpdateAsync(id, request);

            if (student is null)
            {
                return NotFound(new { message = "Student not found." });
            }

            return Ok(student);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpGet("{id:int}/courses")]
    public async Task<IActionResult> GetCourses(int id)
    {
        try
        {
            var courses = await _studentService.GetCoursesAsync(id);
            return Ok(courses);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost("{id:int}/courses/{courseId:int}")]
    public async Task<IActionResult> Enroll(int id, int courseId)
    {
        try
        {
            await _studentService.EnrollAsync(id, courseId);

            return Ok(new
            {
                message = "Student enrolled successfully."
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}/courses/{courseId:int}")]
    public async Task<IActionResult> RemoveCourse(int id, int courseId)
    {
        var removed = await _studentService.RemoveCourseAsync(id, courseId);

        if (!removed)
        {
            return NotFound(new
            {
                message = "The enrollment was not found."
            });
        }

        return NoContent();
    }
}