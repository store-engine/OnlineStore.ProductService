using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.CommonComponent.Auth;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.ProductService.Core.Exceptions.Category;
using OnlineStore.ProductService.Core.Exceptions.Permission;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.UpdateCategory;

public class UpdateCategoryHandler : IRequestHandler<UpdateCategoryRequest, UpdateCategoryResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<UpdateCategoryHandler> _logger;
    private readonly AuthUserService _authService;

    public UpdateCategoryHandler(
        ILogger<UpdateCategoryHandler> logger,
        IServiceProvider serviceProvider,
        AuthUserService authService)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
        _authService = authService;
    }

    public async Task<UpdateCategoryResponse> Handle(UpdateCategoryRequest request, CancellationToken cancellationToken)
    {
        var category = _dbContext.Categories.SingleOrDefault(c => c.Id == request.Id);

        if (category == null)
        {
            throw new CategoryNotFoundError("Category not found");
        }

        var authUser = _authService.AuthUser;

        var permissionAccess = authUser.Roles.Contains(UserRoles.Admin) || authUser.Roles.Contains(UserRoles.Manager);

        if (!permissionAccess)
        {
            throw new PermissionError("You are not allowed to update this category");
        }

        if (CategoryExists(request.Id, request.Name))
        {
            throw new CategoryExistError($"Category with name {request.Name} already exists");
        }

        category.Name = request.Name;
        category.Description = request.Description;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new UpdateCategoryResponse(request);
    }

    private bool CategoryExists(Guid id, string name)
    {
        return _dbContext.Categories.Any(e => e.Name == name && e.Id != id);
    }
}
