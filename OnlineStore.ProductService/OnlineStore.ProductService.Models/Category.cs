namespace OnlineStore.ProductService.Models;

public class Category
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsPublic { get; set; }
    public Guid CreatedBy { get; set; }
    //public virtual List<Product>? Products { get; set; }
    public virtual List<SubCategory>? SubCategories { get; set; }
}
