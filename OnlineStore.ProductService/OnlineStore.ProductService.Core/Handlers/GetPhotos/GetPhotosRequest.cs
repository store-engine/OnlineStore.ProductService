using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.GetPhotos;

public class GetPhotosRequest: IRequest<IQueryable<GetPhotosResponse>>
{
    public Guid[]? Ids { get; set; }
}