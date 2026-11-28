using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.GetCategories;

public class GetCategoriesRequest : IRequest<IQueryable<GetCategoriesResponse>>
{
}
