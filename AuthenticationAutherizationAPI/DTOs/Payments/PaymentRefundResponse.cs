namespace AuthenticationAutherizationAPI.DTOs.Payments;

public class PaymentRefundResponse
{
    public string Id { get; set; } = string.Empty;

    public string PaymentIntentId { get; set; } = string.Empty;

    public string ChargeId { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string Currency { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string? Reason { get; set; }
}
