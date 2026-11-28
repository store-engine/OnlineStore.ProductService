using HotChocolate.Authorization;
using MediatR;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.ProductService.Api.Constants;
using OnlineStore.ProductService.Core.Handlers.AddProductToDiscount;
using OnlineStore.ProductService.Core.Handlers.CreateDiscount;
using OnlineStore.ProductService.Core.Handlers.DeleteDiscount;
using OnlineStore.ProductService.Core.Handlers.RemoveProductFromDiscount;
using OnlineStore.ProductService.Core.Handlers.UpdateDiscount;

namespace OnlineStore.ProductService.Api.Schemas.Mutations;

[ExtendObjectType(ServiceConstants.CommonMMutationType)]
[Authorize(Roles = new[] { UserRoles.Admin, UserRoles.User })]
public class DiscountMutation
{
    private readonly IMediator _mediator;

    public DiscountMutation(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<CreateDiscountResponse> CreateDiscount(CreateDiscountRequest request, CancellationToken cancellationToken) =>
        await _mediator.Send(request, cancellationToken);

    public async Task<UpdateDiscountResponse> UpdateDiscount(UpdateDiscountRequest request, CancellationToken cancellationToken) =>
        await _mediator.Send(request, cancellationToken);

    public async Task<DeleteDiscountResponse> DeleteDiscount(DeleteDiscountRequest request, CancellationToken cancellationToken) =>
        await _mediator.Send(request, cancellationToken);

    public async Task<AddProductToDiscountResponse> AddProductToDiscount(AddProductToDiscountRequest request, CancellationToken cancellationToken) =>
        await _mediator.Send(request, cancellationToken);

    public async Task<RemoveProductFromDiscountResponse> RemoveProductFromDiscount(RemoveProductFromDiscountRequest request, CancellationToken cancellationToken) =>
        await _mediator.Send(request, cancellationToken);
}
