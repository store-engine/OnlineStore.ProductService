using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.GetCategory;

public class GetCategoryRequest: IRequest<GetCategoryResponse>
{
    public Guid Id { get; set; }
}