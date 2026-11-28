using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.GetDiscount;

public class GetDiscountRequest: IRequest<GetDiscountResponse>
{
    public Guid Id { get; set; }
}