using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.DeleteDiscount;

public class DeleteDiscountRequest: IRequest<DeleteDiscountResponse>
{
    public Guid Id { get; set; }
}
