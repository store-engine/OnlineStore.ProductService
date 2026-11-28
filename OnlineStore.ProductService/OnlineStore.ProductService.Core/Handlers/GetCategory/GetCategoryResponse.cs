namespace OnlineStore.ProductService.Core.Handlers.GetCategory;

public class GetCategoryResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public IEnumerable<GetSubCategoryResponse>? SubCategories { get; set; }
    //public IEnumerable<GetSubCategoryResponse>? SubCategories { get; set; }
}