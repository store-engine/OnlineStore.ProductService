using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.CreateDiscount;

public class CreateDiscountRequest: IRequest<CreateDiscountResponse>
{
    public required string ShopName { get; set; }
    public required string Name { get; set; }
    public decimal Percentage { get; set; }
    public DateTime ExpiryDate { get; set; }
    public bool IsActive { get; set; }
}
