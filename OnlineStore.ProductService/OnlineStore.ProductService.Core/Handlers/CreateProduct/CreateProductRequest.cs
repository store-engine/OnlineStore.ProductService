using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.CreateProduct;

public class CreateProductRequest : IRequest<CreateProductResponse>
{
    public required string ShopName { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }
    public Guid SubCategoryId { get; set; }
}
