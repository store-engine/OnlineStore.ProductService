using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.SetVisibilityCategories;

public class SetVisibilityCategoriesRequest: IRequest<SetVisibilityCategoriesResponse>
{
    public required Guid[] Ids { get; set; }
    public required bool IsPublic { get; set; }
}