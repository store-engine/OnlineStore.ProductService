namespace OnlineStore.ProductService.Core.Handlers.GetDiscount;

public class GetDiscountResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public decimal Percentage { get; set; }
    public DateTime ExpiryDate { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsActive { get; set; }
}