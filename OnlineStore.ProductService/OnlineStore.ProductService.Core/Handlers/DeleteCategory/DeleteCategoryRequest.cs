using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.DeleteCategory;

public class DeleteCategoryRequest : IRequest<DeleteCategoryResponse>
{
    public required Guid Id { get; set; }
}
