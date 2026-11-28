using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.GetProduct;

public class GetProductRequest: IRequest<ProductResponse>
{
    public Guid Id { get; set; }
}
