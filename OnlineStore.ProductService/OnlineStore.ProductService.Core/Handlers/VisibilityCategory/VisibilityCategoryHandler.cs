using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.VisibilityCategory;

public class VisibilityCategoryHandler : IRequestHandler<VisibilityCategoryRequest, VisibilityCategoryResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<VisibilityCategoryHandler> _logger;

    public VisibilityCategoryHandler(
        ILogger<VisibilityCategoryHandler> logger,
        IServiceProvider serviceProvider)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
    }

    public async Task<VisibilityCategoryResponse> Handle(VisibilityCategoryRequest request, CancellationToken cancellationToken)
    {
        var category = _dbContext.Categories.SingleOrDefault(c => c.Id == request.Id);

        if (category == null)
        {
            throw new Exception("Category not found");
        }

        category.IsPublic = request.IsPublic;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new VisibilityCategoryResponse(true);
    }
}
