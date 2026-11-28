namespace OnlineStore.ProductService.Models;

public class SubCategory
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsPublic { get; set; }
    public Guid CategoryId { get; set; }
    public virtual required Category Category { get; set; }
    public virtual List<Product>? Products { get; set; }
}
