using System.ComponentModel.DataAnnotations;

namespace AuthenticationAutherizationAPI.DTOs.Payments;

public class RefundPaymentRequest
{
    [Required]
    public string PaymentIntentId { get; set; } = string.Empty;

    [Range(0.01, 1000000.0, ErrorMessage = "Refund amount must be greater than 0.")]
    public decimal? Amount { get; set; }

    public string? Reason { get; set; }
}
