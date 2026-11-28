using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.UpdateProduct;

public class UpdateProductRequest : IRequest<UpdateProductResponse>
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }
    public bool IsPublic { get; set; }
    public Guid SubCategoryId { get; set; }
    public Guid? DiscountId { get; set; }
}
