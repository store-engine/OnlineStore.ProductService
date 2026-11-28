using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.CreateSubCategory;

public class CreateSubCategoryRequest: IRequest<CreateSubCategoryResponse>
{
    public string Name { get; set; }
    public Guid CategoryId { get; set; }
}