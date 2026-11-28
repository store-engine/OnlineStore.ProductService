using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.CommonComponent.Auth;
using OnlineStore.ProductService.Core.Exceptions.Category;
using OnlineStore.ProductService.DataAccess;
using OnlineStore.ProductService.Models;

namespace OnlineStore.ProductService.Core.Handlers.CreateCategory;

public class CreateCategoryHandler : IRequestHandler<CreateCategoryRequest, CreateCategoryResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<CreateCategoryHandler> _logger;
    private readonly AuthUserService _authService;

    public CreateCategoryHandler(
        ILogger<CreateCategoryHandler> logger,
        IServiceProvider serviceProvider,
        AuthUserService authService)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
        _authService = authService;
    }

    public async Task<CreateCategoryResponse> Handle(CreateCategoryRequest request, CancellationToken cancellationToken)
    {
        var category = _dbContext.Categories.SingleOrDefault(c => c.Name == request.Name);

        if (category != null)
        {
            throw new CategoryExistError("Category already exists");
        }

        var authUser = _authService.AuthUser;

        var result = await _dbContext.Categories.AddAsync(new Category
        {
            Name = request.Name,
            Description = request.Description,
            CreatedBy = authUser.UserId,
        }, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new CreateCategoryResponse(result.Entity.Id.ToString());
    }
}
