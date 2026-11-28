using HotChocolate.Authorization;
using MediatR;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.ProductService.Api.Constants;
using OnlineStore.ProductService.Core.Handlers.CreateCategory;
using OnlineStore.ProductService.Core.Handlers.CreateSubCategory;
using OnlineStore.ProductService.Core.Handlers.DeleteCategories;
using OnlineStore.ProductService.Core.Handlers.DeleteCategory;
using OnlineStore.ProductService.Core.Handlers.DeleteSubCategories;
using OnlineStore.ProductService.Core.Handlers.SetVisibilityCategories;
using OnlineStore.ProductService.Core.Handlers.SetVisibilitySubCategories;
using OnlineStore.ProductService.Core.Handlers.UpdateCategory;
using OnlineStore.ProductService.Core.Handlers.UpdateSubCategory;
using OnlineStore.ProductService.Core.Handlers.VisibilityCategory;

namespace OnlineStore.ProductService.Api.Schemas.Mutations;

[ExtendObjectType(ServiceConstants.CommonMMutationType)]
[Authorize(Roles = new[] { UserRoles.Admin, UserRoles.Manager })]
public class CategoryMutation
{
    private readonly IMediator _mediator;

    public CategoryMutation(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<CreateCategoryResponse> CreateCategory(CreateCategoryRequest request, CancellationToken cancellationToken) =>
        await _mediator.Send(request, cancellationToken);

    public async Task<UpdateCategoryResponse> UpdateCategory(UpdateCategoryRequest request, CancellationToken cancellationToken) =>
        await _mediator.Send(request, cancellationToken);

    public async Task<DeleteCategoryResponse> DeleteCategory(DeleteCategoryRequest request, CancellationToken cancellationToken) =>
        await _mediator.Send(request, cancellationToken);

    [Obsolete]
    public async Task<VisibilityCategoryResponse> SetVisibilityCategory(VisibilityCategoryRequest request, CancellationToken cancellationToken) =>
        await _mediator.Send(request, cancellationToken);

    public async Task<SetVisibilityCategoriesResponse> SetVisibilityCategories(SetVisibilityCategoriesRequest request, CancellationToken cancellationToken) =>
        await _mediator.Send(request, cancellationToken);

    public async Task<SetVisibilitySubCategoriesResponse> SetVisibilitySubCategories(SetVisibilitySubCategoriesRequest request, CancellationToken cancellationToken) =>
        await _mediator.Send(request, cancellationToken);

    public async Task<CreateSubCategoryResponse> CreateSubCategory(CreateSubCategoryRequest request, CancellationToken cancellationToken) =>
        await _mediator.Send(request, cancellationToken);

    public async Task<DeleteCategoriesResponse> DeleteCategories(DeleteCategoriesRequest request, CancellationToken cancellationToken) =>
        await _mediator.Send(request, cancellationToken);

    public async Task<DeleteSubCategoriesResponse> DeleteSubCategories(DeleteSubCategoriesRequest request, CancellationToken cancellationToken) =>
        await _mediator.Send(request, cancellationToken);

    public async Task<UpdateSubCategoryResponse> UpdateSubCategory(UpdateSubCategoryRequest request, CancellationToken cancellationToken) =>
        await _mediator.Send(request, cancellationToken);
}
