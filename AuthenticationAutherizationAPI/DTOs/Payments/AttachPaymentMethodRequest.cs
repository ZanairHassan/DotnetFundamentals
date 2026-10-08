using System.ComponentModel.DataAnnotations;

namespace AuthenticationAutherizationAPI.DTOs.Payments;

public class AttachPaymentMethodRequest
{
    [Required]
    public string CustomerId { get; set; } = string.Empty;

    [Required]
    public string Token { get; set; } = string.Empty;
}
