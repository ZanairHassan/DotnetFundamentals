namespace AuthenticationAutherizationAPI.DTOs.Payments;

public class PaymentIntentResponse
{
    public string Id { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string Currency { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string CustomerId { get; set; } = string.Empty;

    public string? PaymentMethodId { get; set; }

    public string? ClientSecret { get; set; }

    public string? Description { get; set; }

    public string? LatestChargeId { get; set; }
}
