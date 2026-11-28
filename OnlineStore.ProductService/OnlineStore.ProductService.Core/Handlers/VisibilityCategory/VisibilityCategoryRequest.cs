using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.VisibilityCategory;

public class VisibilityCategoryRequest : IRequest<VisibilityCategoryResponse>
{
    public required Guid Id { get; set; }
    public required bool IsPublic { get; set; }
}
