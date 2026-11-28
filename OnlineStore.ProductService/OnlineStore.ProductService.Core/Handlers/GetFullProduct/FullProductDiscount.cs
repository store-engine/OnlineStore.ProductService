using OnlineStore.ProductService.Core.Handlers.GetProducts;

namespace OnlineStore.ProductService.Core.Handlers.GetFullProduct
{
    public class FullProductDiscount: ProductDiscountResponse
    {
        public Guid Id { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
    }
}