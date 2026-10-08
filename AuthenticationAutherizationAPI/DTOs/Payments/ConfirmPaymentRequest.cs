using System.ComponentModel.DataAnnotations;

namespace AuthenticationAutherizationAPI.DTOs.Payments;

public class ConfirmPaymentRequest
{
    [Required]
    public string PaymentIntentId { get; set; } = string.Empty;
}
