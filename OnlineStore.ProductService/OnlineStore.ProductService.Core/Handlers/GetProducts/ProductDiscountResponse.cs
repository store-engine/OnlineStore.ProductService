namespace OnlineStore.ProductService.Core.Handlers.GetProducts;

public class ProductDiscountResponse
{
    public required string Name { get; set; }
    public decimal Percentage { get; set; }
    public DateTime ExpiryDate { get; set; }
}
