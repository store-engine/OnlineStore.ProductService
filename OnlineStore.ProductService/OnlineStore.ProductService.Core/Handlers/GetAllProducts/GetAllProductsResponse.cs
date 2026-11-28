using OnlineStore.ProductService.Core.Handlers.GetProducts;

namespace OnlineStore.ProductService.Core.Handlers.GetAllProducts;

public class GetAllProductsResponse : GetProductsResponse
{
    public bool IsDeleted { get; set; }
    public bool IsPublic { get; set; }
    public int Count { get; set; }

    public new AllProductsDiscount? Discount { get; set; }
}
