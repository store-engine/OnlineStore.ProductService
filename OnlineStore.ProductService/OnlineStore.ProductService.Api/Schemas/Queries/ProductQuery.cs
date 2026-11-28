using HotChocolate.Authorization;
using MediatR;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.ProductService.Api.Constants;
using OnlineStore.ProductService.Api.Schemas.FilterTypes;
using OnlineStore.ProductService.Api.Schemas.SortTypes;
using OnlineStore.ProductService.Core.Handlers.GetAllProducts;
using OnlineStore.ProductService.Core.Handlers.GetFullProduct;
using OnlineStore.ProductService.Core.Handlers.GetPhotos;
using OnlineStore.ProductService.Core.Handlers.GetProduct;
using OnlineStore.ProductService.Core.Handlers.GetProducts;

namespace OnlineStore.ProductService.Api.Schemas.Queries;

[ExtendObjectType(ServiceConstants.CommonQueryType)]
public class ProductQuery
{
    private readonly IMediator _mediator;

    public ProductQuery(IMediator mediator)
    {
        _mediator = mediator;
    }

    [UseServiceScope]
    [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = 10)]
    [UseSorting<ProductsSortInputType>]
    [UseFiltering<ProductsFilterInputType>]
    public async Task<IQueryable<GetProductsResponse>> GetProducts(CancellationToken cancellationToken) =>
        await _mediator.Send(new GetProductsRequest(), cancellationToken);

    [UseServiceScope]
    public async Task<IQueryable<GetPhotosResponse>> GetPhotos(GetPhotosRequest request, CancellationToken cancellationToken) =>
        await _mediator.Send(request, cancellationToken);

    [Authorize(Roles = new[] { UserRoles.Admin, UserRoles.Manager, UserRoles.User })]
    [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = 10)]
    [UseSorting<AllProductsSortInputType>]
    [UseFiltering<AllProductsFilterInputType>]
    public async Task<IQueryable<GetAllProductsResponse>> GetAllProducts(GetAllProductsRequest request, CancellationToken cancellationToken) =>
        await _mediator.Send(request, cancellationToken);

    public async Task<ProductResponse> GetProduct(GetProductRequest request, CancellationToken cancellationToken) =>
        await _mediator.Send(request, cancellationToken);

    public async Task<ProductResponse> GetProductById(Guid id, CancellationToken cancellationToken) =>
        await _mediator.Send(new GetProductRequest() { Id = id }, cancellationToken);

    [Authorize(Roles = new[] { UserRoles.Admin, UserRoles.Manager, UserRoles.User })]
    public async Task<GetFullProductResponse> GetFullProduct(GetFullProductRequest request, CancellationToken cancellationToken) =>
        await _mediator.Send(request, cancellationToken);
}
