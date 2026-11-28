using HotChocolate.Authorization;
using MediatR;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.ProductService.Api.Constants;
using OnlineStore.ProductService.Core.Handlers.AddPhoto;
using OnlineStore.ProductService.Core.Handlers.CreateProduct;
using OnlineStore.ProductService.Core.Handlers.DeleteProduct;
using OnlineStore.ProductService.Core.Handlers.UpdateProduct;
using OnlineStore.ProductService.Core.Handlers.DeletePhoto;
using OnlineStore.ProductService.Core.Handlers.DeleteProducts;
using OnlineStore.ProductService.Core.Handlers.SetVisibilityProducts;
using OnlineStore.ProductService.Core.Handlers.SetMainPhoto;

namespace OnlineStore.ProductService.Api.Schemas.Mutations
{
    [ExtendObjectType(ServiceConstants.CommonMMutationType)]
    //[Authorize(Roles = new[] { UserRoles.Admin, UserRoles.User, UserRoles.Manager })]
    //[Authorize]
    public class ProductMutation
    {
        private readonly IMediator _mediator;

        public ProductMutation(IMediator mediator)
        {
            _mediator = mediator;
        }

        // it needs for User role. Should be investigated why it doesn't work for this role.
        [AllowAnonymous]
        public async Task<CreateProductResponse> CreateProduct(CreateProductRequest request, CancellationToken cancellationToken) =>
            await _mediator.Send(request, cancellationToken);

        [AllowAnonymous]
        public async Task<UpdateProductResponse> UpdateProduct(UpdateProductRequest request, CancellationToken cancellationToken) =>
            await _mediator.Send(request, cancellationToken);

        [Obsolete("Use DeleteProducts mutation instead")]
        public async Task<DeleteProductResponse> DeleteProduct(DeleteProductRequest request, CancellationToken cancellationToken) =>
            await _mediator.Send(request, cancellationToken);

        [AllowAnonymous]
        public async Task<AddPhotoResponse> AddPhoto(AddPhotoRequest request, CancellationToken cancellationToken) =>
            await _mediator.Send(request, cancellationToken);

        [AllowAnonymous]
        public async Task<DeletePhotoResponse> DeletePhoto(DeletePhotoRequest request, CancellationToken cancellationToken) =>
            await _mediator.Send(request, cancellationToken);

        [AllowAnonymous]
        public async Task<DeleteProductsResponse> DeleteProducts(DeleteProductsRequest request, CancellationToken cancellationToken) =>
            await _mediator.Send(request, cancellationToken);

        [AllowAnonymous]
        public async Task<SetVisibilityProductsResponse> SetVisibilityProducts(SetVisibilityProductsRequest request, CancellationToken cancellationToken) =>
            await _mediator.Send(request, cancellationToken);

        [AllowAnonymous]
        public async Task<SetMainPhotoResponse> SetMainPhoto(SetMainPhotoRequest request, CancellationToken cancellationToken) =>
            await _mediator.Send(request, cancellationToken);
    }
}
