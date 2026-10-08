using System.ComponentModel.DataAnnotations;

namespace AuthenticationAutherizationAPI.DTOs.Payments;

public class CreatePaymentProductRequest
{
    [Required]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
