using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.SetMainPhoto;

public class SetMainPhotoRequest: IRequest<SetMainPhotoResponse>
{
    public Guid ProductId { get; set; }

    public Guid PhotoId { get; set; }
}