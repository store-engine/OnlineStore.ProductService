using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.GetAllCategories;

public class GetAllCategoriesRequest : IRequest<IQueryable<GetAllCategoriesResponse>>
{
}
