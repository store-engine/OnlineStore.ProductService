using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Exceptions.Category;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.DeleteCategories;

public class DeleteCategoriesHandler: IRequestHandler<DeleteCategoriesRequest, DeleteCategoriesResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<DeleteCategoriesHandler> _logger;

    public DeleteCategoriesHandler(
               ILogger<DeleteCategoriesHandler> logger,
                      IServiceProvider serviceProvider)
    {
        _logger = logger;
        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
    }

    public async Task<DeleteCategoriesResponse> Handle(DeleteCategoriesRequest request, CancellationToken cancellationToken)
    {
        var categories = _dbContext.Categories.Where(c => request.Ids.Contains(c.Id)).ToList();
        if (categories.Count != request.Ids.Count())
        {
            throw new CategoryNotFoundError("Some categories not found");
        }

        foreach (var category in categories)
        {
            category.IsDeleted = true;
            category.SubCategories?.ToList().ForEach(x => x.IsDeleted = true);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new DeleteCategoriesResponse(true);
    }
}
