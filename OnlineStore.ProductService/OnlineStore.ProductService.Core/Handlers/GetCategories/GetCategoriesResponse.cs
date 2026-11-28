using OnlineStore.ProductService.Core.Handlers.GetCategory;

namespace OnlineStore.ProductService.Core.Handlers.GetCategories;

public class GetCategoriesResponse()
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public IEnumerable<GetSubCategoryResponse>? SubCategories { get; set; }
}
