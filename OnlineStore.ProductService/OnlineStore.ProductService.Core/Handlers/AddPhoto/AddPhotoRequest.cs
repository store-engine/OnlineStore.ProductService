using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.AddPhoto;

public class AddPhotoRequest: IRequest<AddPhotoResponse>
{
    public Guid ProductId { get; set; }
    public string? Title { get; set; }
    public required string Image { get; set; }
}
