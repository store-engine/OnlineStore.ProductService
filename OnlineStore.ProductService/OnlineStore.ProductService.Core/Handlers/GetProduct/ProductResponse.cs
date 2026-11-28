using OnlineStore.ProductService.Core.Handlers.GetProducts;

namespace OnlineStore.ProductService.Core.Handlers.GetProduct;

public class ProductResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public required ProductSubCategoryResponse SubCategory { get; set; }
    public ProductDiscountResponse? Discount { get; set; }
    public IEnumerable<ProductImageResponse>? Images { get; set; }

}
