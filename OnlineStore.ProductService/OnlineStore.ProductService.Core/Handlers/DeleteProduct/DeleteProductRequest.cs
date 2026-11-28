using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.DeleteProduct;

public class DeleteProductRequest : IRequest<DeleteProductResponse>
{
    public Guid Id { get; set; }
}
