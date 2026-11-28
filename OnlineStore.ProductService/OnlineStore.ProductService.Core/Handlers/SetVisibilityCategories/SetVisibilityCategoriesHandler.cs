using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Exceptions.Category;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.SetVisibilityCategories;

//mark it as deprecated
[Obsolete]
public class SetVisibilityCategoriesHandler: IRequestHandler<SetVisibilityCategoriesRequest, SetVisibilityCategoriesResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<SetVisibilityCategoriesHandler> _logger;

    public SetVisibilityCategoriesHandler(
               ILogger<SetVisibilityCategoriesHandler> logger,
                      IServiceProvider serviceProvider)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
    }

    public async Task<SetVisibilityCategoriesResponse> Handle(SetVisibilityCategoriesRequest request, CancellationToken cancellationToken)
    {
        var categories = _dbContext.Categories.Where(c => request.Ids.Contains(c.Id)).ToList();

        if (categories.Count != request.Ids.Length)
        {
            throw new CategoryNotFoundError("Categories not found");
        }

        foreach (var category in categories)
        {
            category.IsPublic = request.IsPublic;
        }

        await _dbContext.SaveChangesAsync();

        return new SetVisibilityCategoriesResponse(true);
    }
}
