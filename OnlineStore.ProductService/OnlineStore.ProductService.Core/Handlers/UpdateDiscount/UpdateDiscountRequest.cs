using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.UpdateDiscount;

public class UpdateDiscountRequest: IRequest<UpdateDiscountResponse>
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public decimal Percentage { get; set; }
    public DateTime ExpiryDate { get; set; }
    public bool IsActive { get; set; }
}
