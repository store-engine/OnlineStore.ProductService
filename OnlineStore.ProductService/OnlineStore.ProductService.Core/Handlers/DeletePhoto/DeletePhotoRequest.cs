using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.DeletePhoto;

public class DeletePhotoRequest: IRequest<DeletePhotoResponse>
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
}
