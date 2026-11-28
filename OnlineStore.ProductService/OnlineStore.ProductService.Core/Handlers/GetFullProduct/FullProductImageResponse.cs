using OnlineStore.ProductService.Core.Handlers.GetProduct;

namespace OnlineStore.ProductService.Core.Handlers.GetFullProduct
{
    public class FullProductImageResponse: ProductImageResponse
    {
        public bool IsDeleted { get; set; }
    }
}