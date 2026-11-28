namespace OnlineStore.ProductService.Models;

public class Photo
{
    public Guid Id { get; set; }
    public string? Title { get; set; }
    public required string Image { get; set; }
    public bool IsDeleted { get; set; }
    public Guid ProductId { get; set; }
    public bool IsMain { get; set; }
    public virtual required Product Product { get; set; }
}
