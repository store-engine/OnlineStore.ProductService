using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.DeleteCategories;

public class DeleteCategoriesRequest: IRequest<DeleteCategoriesResponse>
{
    public Guid[] Ids { get; set; }
}