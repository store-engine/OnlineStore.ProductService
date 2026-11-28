namespace OnlineStore.ProductService.Core.Handlers.GetDiscount;

public class ProductResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsPublic { get; set; }
}