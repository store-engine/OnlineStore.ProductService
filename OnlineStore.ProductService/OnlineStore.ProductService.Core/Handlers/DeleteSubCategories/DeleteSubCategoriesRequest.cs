using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.DeleteSubCategories;

public class DeleteSubCategoriesRequest: IRequest<DeleteSubCategoriesResponse>
{
    public Guid[] Ids { get; set; }
}