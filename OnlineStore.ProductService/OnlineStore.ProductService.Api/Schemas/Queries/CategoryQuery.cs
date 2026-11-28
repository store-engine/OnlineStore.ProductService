using HotChocolate.Authorization;
using MediatR;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.ProductService.Api.Constants;
using OnlineStore.ProductService.Api.Schemas.FilterTypes;
using OnlineStore.ProductService.Api.Schemas.SortTypes;
using OnlineStore.ProductService.Core.Handlers.GetAllCategories;
using OnlineStore.ProductService.Core.Handlers.GetCategories;
using OnlineStore.ProductService.Core.Handlers.GetCategory;

namespace OnlineStore.ProductService.Api.Schemas.Queries;

[ExtendObjectType(ServiceConstants.CommonQueryType)]
public class CategoryQuery
{
    private readonly IMediator _mediator;

    public CategoryQuery(IMediator mediator)
    {
        _mediator = mediator;
    }

    [UseServiceScope]
    [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = 10)]
    //[UseProjection] // should be after paging
    [UseSorting<CategoriesSortInputType>]
    [UseFiltering<CategoriesFilterInputType>]
    public async Task<IQueryable<GetCategoriesResponse>> GetCategories(CancellationToken cancellationToken) =>
        await _mediator.Send(new GetCategoriesRequest(), cancellationToken);

    [Authorize(Roles = new[] { UserRoles.Admin, UserRoles.Manager })]
    [UseServiceScope]
    [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = 10)]
    [UseSorting<AllCategoriesSortInputType>]
    [UseFiltering<AllCategoriesFilterInputType>]
    public async Task<IQueryable<GetAllCategoriesResponse>> GetAllCategories(CancellationToken cancellationToken) =>
        await _mediator.Send(new GetAllCategoriesRequest(), cancellationToken);

    public async Task<GetCategoryResponse> GetCategory(Guid id, CancellationToken cancellationToken) =>
        await _mediator.Send(new GetCategoryRequest { Id = id }, cancellationToken);
}