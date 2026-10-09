using System.ComponentModel.DataAnnotations;

namespace AuthenticationAutherizationAPI.DTOs.Students;

public class CreateStudentRequest
{
    [Required]
    [StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;
}