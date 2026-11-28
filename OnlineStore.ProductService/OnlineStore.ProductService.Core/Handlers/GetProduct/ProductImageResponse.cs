namespace OnlineStore.ProductService.Core.Handlers.GetProduct;

public class ProductImageResponse
{
    public Guid Id { get; set; }
    public required string Image { get; set; }
    public bool IsMain { get; set; }
    public string? Title { get; set; }
}