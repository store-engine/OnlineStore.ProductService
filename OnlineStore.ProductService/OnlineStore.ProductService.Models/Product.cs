namespace OnlineStore.ProductService.Models;

public class Product
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsPublic { get; set; }
    public Guid SubCategoryId { get; set; }
    public Guid? DiscountId { get; set; }
    public int Count { get; set; }
    public Guid ShopId { get; set; }
    
    public virtual required Shop Shop { get; set; }
    //public virtual required Category Category { get; set; }
    public virtual SubCategory? SubCategory { get; set; }
    public virtual List<Photo>? Photos { get; set; }
    public virtual Discount? Discount { get; set; }
}