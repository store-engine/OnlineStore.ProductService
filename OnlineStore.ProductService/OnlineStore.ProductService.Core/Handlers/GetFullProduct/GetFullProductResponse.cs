using OnlineStore.ProductService.Core.Handlers.GetProduct;

namespace OnlineStore.ProductService.Core.Handlers.GetFullProduct;

public class GetFullProductResponse : ProductResponse
{
    public bool IsDeleted { get; set; }
    public bool IsPublic { get; set; }
    public int Count { get; set; }
    public new FullProductDiscount? Discount { get; set; }
    public new IEnumerable<FullProductImageResponse>? Images { get; set; }
}
