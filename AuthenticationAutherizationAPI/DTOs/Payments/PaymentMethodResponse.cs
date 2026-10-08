namespace AuthenticationAutherizationAPI.DTOs.Payments;

public class PaymentMethodResponse
{
    public string Id { get; set; } = string.Empty;

    public string CustomerId { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public string CardBrand { get; set; } = string.Empty;

    public string CardLast4 { get; set; } = string.Empty;
}
