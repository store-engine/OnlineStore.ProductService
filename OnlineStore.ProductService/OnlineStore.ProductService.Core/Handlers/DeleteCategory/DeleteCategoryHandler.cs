using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.CommonComponent.Auth;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.DeleteCategory;

public class DeleteCategoryHandler : IRequestHandler<DeleteCategoryRequest, DeleteCategoryResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<DeleteCategoryHandler> _logger;
    private readonly AuthUserService _authService;

    public DeleteCategoryHandler(
        ILogger<DeleteCategoryHandler> logger,
        IServiceProvider serviceProvider,
        AuthUserService authService)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
        _authService = authService;
    }

    public async Task<DeleteCategoryResponse> Handle(DeleteCategoryRequest request, CancellationToken cancellationToken)
    {
        var category = _dbContext.Categories.SingleOrDefault(c => c.Id == request.Id && c.IsDeleted == false);

        if (category == null)
        {
            throw new Exception("Category not found");
        }

        var authUser = _authService.AuthUser;

        if (category.CreatedBy != authUser.UserId)
        {
            throw new Exception("You are not allowed to update this category");
        }


        category.IsDeleted = true;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new DeleteCategoryResponse(true);
    }
}
