namespace AuthenticationAutherizationAPI.DTOs.Products;

public class ProductResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public Guid TenantId { get; set; }
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}