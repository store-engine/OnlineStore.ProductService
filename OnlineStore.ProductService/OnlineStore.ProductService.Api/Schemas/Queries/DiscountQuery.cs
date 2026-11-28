using HotChocolate.Authorization;
using MediatR;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.ProductService.Api.Constants;
using OnlineStore.ProductService.Api.Schemas.FilterTypes;
using OnlineStore.ProductService.Api.Schemas.SortTypes;
using OnlineStore.ProductService.Core.Handlers.GetAllDiscounts;
using OnlineStore.ProductService.Core.Handlers.GetDiscount;

namespace OnlineStore.ProductService.Api.Schemas.Queries;

[ExtendObjectType(ServiceConstants.CommonQueryType)]
public class DiscountQuery
{
    private readonly IMediator _mediator;

    public DiscountQuery(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Authorize(Roles = new[] { UserRoles.Admin, UserRoles.User })]
    [UseServiceScope]
    [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = 10)]
    [UseSorting<AllDiscountsSortInputType>]
    [UseFiltering<AllDiscountsFilterInputType>]
    public async Task<IQueryable<GetAllDiscountsResponse>> GetAllDiscounts(GetAllDiscountsRequest request, CancellationToken cancellationToken) =>
        await _mediator.Send(request, cancellationToken);

    [Authorize(Roles = new[] { UserRoles.Admin, UserRoles.User })]
    [UseServiceScope]
    public async Task<GetDiscountResponse> GetDiscount(GetDiscountRequest request, CancellationToken cancellationToken) =>
        await _mediator.Send(request, cancellationToken);
}
