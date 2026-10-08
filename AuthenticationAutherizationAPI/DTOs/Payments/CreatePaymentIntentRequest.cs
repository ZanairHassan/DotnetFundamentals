using System.ComponentModel.DataAnnotations;

namespace AuthenticationAutherizationAPI.DTOs.Payments;

public class CreatePaymentIntentRequest
{
    [Required]
    public string CustomerId { get; set; } = string.Empty;

    [Range(0.50, 1000000.0, ErrorMessage = "Amount must be at least 0.50.")]
    public decimal Amount { get; set; }

    public string Currency { get; set; } = "usd";

    public string Description { get; set; } = string.Empty;
}
