namespace OnlineStore.ProductService.Models;

public class Discount
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public decimal Percentage { get; set; }
    public DateTime ExpiryDate { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsActive { get; set; }
    public Guid ShopId { get; set; }

    public virtual required Shop Shop { get; set; }
    public virtual List<Product>? Products { get; set; }
}
