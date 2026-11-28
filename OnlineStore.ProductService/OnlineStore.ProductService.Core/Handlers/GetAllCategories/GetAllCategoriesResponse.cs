using OnlineStore.ProductService.Core.Handlers.GetCategory;

namespace OnlineStore.ProductService.Core.Handlers.GetAllCategories;

public class GetAllCategoriesResponse
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsPublic { get; set; }
    public IEnumerable<GetSubCategoryResponse>? SubCategories { get; set; }
}
