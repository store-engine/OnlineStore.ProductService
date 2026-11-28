using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.GetFullProduct;

public class GetFullProductRequest: IRequest<GetFullProductResponse>
{
    public Guid Id { get; set; }
}
