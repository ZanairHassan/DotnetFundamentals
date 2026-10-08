namespace AuthenticationAutherizationAPI.DTOs.Payments;

public class PaymentPriceResponse
{
    public string Id { get; set; } = string.Empty;

    public string ProductId { get; set; } = string.Empty;

    public decimal UnitAmount { get; set; }

    public string Currency { get; set; } = string.Empty;

    public bool Active { get; set; }
}
