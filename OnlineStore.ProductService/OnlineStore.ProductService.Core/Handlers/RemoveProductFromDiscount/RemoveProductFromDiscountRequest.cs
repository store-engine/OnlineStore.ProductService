using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.RemoveProductFromDiscount;

public class RemoveProductFromDiscountRequest: IRequest<RemoveProductFromDiscountResponse>
{
    public Guid DiscountId { get; set; }
    public Guid ProductId { get; set; }
}