using System.ComponentModel.DataAnnotations;

namespace AuthenticationAutherizationAPI.DTOs.Payments;

public class CreatePriceRequest
{
    [Required]
    public string ProductId { get; set; } = string.Empty;

    [Range(0.01, 1000000.0, ErrorMessage = "Amount must be greater than 0.")]
    public decimal Amount { get; set; }

    public string Currency { get; set; } = "usd";
}
