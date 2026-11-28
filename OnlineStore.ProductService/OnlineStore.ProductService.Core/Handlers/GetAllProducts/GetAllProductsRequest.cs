using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.GetAllProducts;

public class GetAllProductsRequest : IRequest<IQueryable<GetAllProductsResponse>>
{
    public string ShopName { get; set; }
}
