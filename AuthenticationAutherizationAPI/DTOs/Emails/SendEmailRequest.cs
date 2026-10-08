using System.ComponentModel.DataAnnotations;

namespace AuthenticationAutherizationAPI.DTOs.Emails;

public class SendEmailRequest
{
    [Required]
    [EmailAddress]
    public string ToEmail { get; set; } = string.Empty;

    [Required]
    public string Subject { get; set; } = string.Empty;

    [Required]
    public string Body { get; set; } = string.Empty;

    public bool IsHtml { get; set; } = true;
}
