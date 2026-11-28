using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.SetVisibilitySubCategories;

public class SetVisibilitySubCategoriesRequest: IRequest<SetVisibilitySubCategoriesResponse>
{
    public required Guid[] Ids { get; set; }
    public required bool IsPublic { get; set; }
}