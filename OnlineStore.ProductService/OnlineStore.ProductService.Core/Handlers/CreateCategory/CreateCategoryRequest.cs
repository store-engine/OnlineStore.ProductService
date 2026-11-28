using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.CreateCategory;

public class CreateCategoryRequest : IRequest<CreateCategoryResponse>
{
    public required string Name { get; set; }
    public string? Description { get; set; }
}
