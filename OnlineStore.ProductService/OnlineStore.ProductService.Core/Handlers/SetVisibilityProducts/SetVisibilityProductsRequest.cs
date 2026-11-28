using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.SetVisibilityProducts;

public class SetVisibilityProductsRequest: IRequest<SetVisibilityProductsResponse>
{
    public required Guid[] Ids { get; set; }
    public bool isPublic { get; set; }
}