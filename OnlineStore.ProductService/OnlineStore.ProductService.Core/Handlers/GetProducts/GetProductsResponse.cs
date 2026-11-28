using OnlineStore.ProductService.Core.Handlers.GetProduct;

namespace OnlineStore.ProductService.Core.Handlers.GetProducts;

public class GetProductsResponse
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public required string Description { get; set; }

    public decimal Price { get; set; }

    public string ShopName { get; set; }

    public string SubCategoryName { get; set; }

    public Guid SubCategoryId { get; set; }

    public string CategoryName { get; set; }

    public Guid CategoryId { get; set; }

    public ProductDiscountResponse? Discount { get; set; }

    public string? Image { get; set; }
}
