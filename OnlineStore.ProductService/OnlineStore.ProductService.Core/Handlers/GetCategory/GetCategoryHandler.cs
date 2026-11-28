using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Exceptions.Category;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.GetCategory;

public class GetCategoryHandler: IRequestHandler<GetCategoryRequest, GetCategoryResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<GetCategoryHandler> _logger;

    public GetCategoryHandler(
               ILogger<GetCategoryHandler> logger,
                      IServiceProvider serviceProvider)
    {
        _logger = logger;
        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
    }

    public async Task<GetCategoryResponse> Handle(GetCategoryRequest request, CancellationToken cancellationToken)
    {
        var category = await _dbContext.Categories
            .Include(x => x.SubCategories)
            .FirstOrDefaultAsync(x => x.Id == request.Id);

        if (category == null)
        {
               throw new CategoryNotFoundError("Category not found");
        }

        return new GetCategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            SubCategories = category.SubCategories.Select(x => new GetSubCategoryResponse
            {
                Id = x.Id,
                Name = x.Name
            })
        };
    }
}
