using MediatR;

namespace OnlineStore.ProductService.Core.Handlers.GetAllDiscounts;

public class GetAllDiscountsRequest: IRequest<IQueryable<GetAllDiscountsResponse>>
{
    public string ShopName { get; set; }
}