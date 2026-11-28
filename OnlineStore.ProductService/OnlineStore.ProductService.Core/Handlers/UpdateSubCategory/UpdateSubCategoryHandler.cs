using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.CommonComponent.Auth;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.ProductService.Core.Exceptions.Category;
using OnlineStore.ProductService.Core.Exceptions.Permission;
using OnlineStore.ProductService.DataAccess;
using StackExchange.Redis;

namespace OnlineStore.ProductService.Core.Handlers.UpdateSubCategory;

public class UpdateSubCategoryHandler : IRequestHandler<UpdateSubCategoryRequest, UpdateSubCategoryResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<UpdateSubCategoryHandler> _logger;
    private readonly AuthUserService _authService;
    public UpdateSubCategoryHandler(
        ILogger<UpdateSubCategoryHandler> logger,
        IServiceProvider serviceProvider,
        AuthUserService authService
        )
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>()
                        ?? throw new ArgumentNullException(nameof(_dbContext));
        _authService = authService;
    }

    public async Task<UpdateSubCategoryResponse> Handle(UpdateSubCategoryRequest request, CancellationToken cancellationToken)
    {
        var subCategory = _dbContext.SubCategories.SingleOrDefault(c => c.Id == request.Id);
        if (subCategory == null)
        {
            throw new SubCategoryNotFoundError("SubCategory not found");
        }

        var authUser = _authService.AuthUser;

        var permissionAccess = authUser.Roles.Contains(UserRoles.Admin) || authUser.Roles.Contains(UserRoles.Manager);

        if (!permissionAccess)
        {
            throw new PermissionError("You are not allowed to update this subcategory");
        }

        if (SubCategoryExists(request.Id, request.Name))
        {
            throw new SubCategoryExistError($"SubCategory with name {request.Name} already exists");
        }

        subCategory.Name = request.Name;
        subCategory.Description = request.Description;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new UpdateSubCategoryResponse(request);
    }

    private bool SubCategoryExists(Guid id, string name)
    {
        return _dbContext.SubCategories
            .Any(c => c.Name == name && c.Id != id && c.IsDeleted == false);
    }
}
