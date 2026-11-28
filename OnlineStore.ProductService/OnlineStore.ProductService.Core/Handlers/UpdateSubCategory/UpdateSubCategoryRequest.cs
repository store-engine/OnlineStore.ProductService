using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.UpdateSubCategory;

public class UpdateSubCategoryRequest : IRequest<UpdateSubCategoryResponse>
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
}
