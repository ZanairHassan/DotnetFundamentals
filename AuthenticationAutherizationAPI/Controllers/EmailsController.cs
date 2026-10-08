using AuthenticationAutherizationAPI.Configuration;
using AuthenticationAutherizationAPI.DTOs.Emails;
using AuthenticationAutherizationAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AuthenticationAutherizationAPI.Controllers;

[ApiController]
[ApiVersion("1")]
[Route("api/v{version:apiVersion}/[controller]")]
[AllowAnonymous]
public class EmailsController : ControllerBase
{
    private readonly IEmailSender _emailSender;
    private readonly SmtpSettings _smtpSettings;
    private readonly ILogger<EmailsController> _logger;

    public EmailsController(
        IEmailSender emailSender,
        IOptions<SmtpSettings> smtpOptions,
        ILogger<EmailsController> logger)
    {
        _emailSender = emailSender;
        _smtpSettings = smtpOptions.Value;
        _logger = logger;
    }

    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        var isConfigured = !string.IsNullOrWhiteSpace(_smtpSettings.Host) &&
                           !string.IsNullOrWhiteSpace(_smtpSettings.Username);

        return Ok(new
        {
            status = isConfigured ? "Ready" : "NotConfigured",
            host = _smtpSettings.Host,
            port = _smtpSettings.Port,
            enableSsl = _smtpSettings.EnableSsl,
            fromEmail = _smtpSettings.FromEmail,
            fromName = _smtpSettings.FromName,
            isConfigured
        });
    }

    [HttpPost("send")]
    public async Task<IActionResult> SendEmail([FromBody] SendEmailRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ToEmail))
        {
            return BadRequest(new { error = "Recipient email address is required." });
        }

        try
        {
            await _emailSender.SendEmailAsync(request.ToEmail, request.Subject, request.Body);
            return Ok(new { message = "Email dispatched successfully.", recipient = request.ToEmail });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {Recipient}", request.ToEmail);
            return StatusCode(StatusCodes.Status502BadGateway, new
            {
                error = "Failed to dispatch email via SMTP.",
                details = ex.Message
            });
        }
    }
}
