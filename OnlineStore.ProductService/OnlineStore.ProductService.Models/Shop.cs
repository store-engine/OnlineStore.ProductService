namespace OnlineStore.ProductService.Models;

public class Shop
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public bool IsPublic { get; set; }
    public bool IsDeleted { get; set; }

    public virtual IEnumerable<Product>? Products { get; set; }
    public virtual IEnumerable<Discount>? Discounts { get; set; }
}
