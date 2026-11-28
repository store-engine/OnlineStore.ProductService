using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.AddProductToDiscount;

public class AddProductToDiscountRequest: IRequest<AddProductToDiscountResponse>
{
    public Guid DiscountId { get; set; }
    public Guid ProductId { get; set; }
}
