using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.GetProducts;

public class GetProductsRequest: IRequest<IQueryable<GetProductsResponse>>
{
}
