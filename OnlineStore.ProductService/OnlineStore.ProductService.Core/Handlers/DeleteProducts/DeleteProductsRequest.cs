using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.DeleteProducts;

public class DeleteProductsRequest: IRequest<DeleteProductsResponse>
{
    public Guid[] Ids { get; set; }
}