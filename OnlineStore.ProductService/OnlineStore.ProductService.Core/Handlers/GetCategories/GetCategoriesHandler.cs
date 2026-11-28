using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Handlers.GetCategory;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.GetCategories;

public class GetCategoriesHandler : IRequestHandler<GetCategoriesRequest, IQueryable<GetCategoriesResponse>>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<GetCategoriesHandler> _logger;

    public GetCategoriesHandler(
        ILogger<GetCategoriesHandler> logger,
        IServiceProvider serviceProvider)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
    }

    public async Task<IQueryable<GetCategoriesResponse>> Handle(GetCategoriesRequest request, CancellationToken cancellationToken) =>        _dbContext.Categories
            .Include(x => x.SubCategories)
            .Where(c => c.IsDeleted == false && c.IsPublic == true)
            .Select(x => new GetCategoriesResponse
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                SubCategories = x.SubCategories
                .Where(x => x.IsPublic == true && x.IsDeleted == false)
                .Select(x => new GetSubCategoryResponse
                {
                    Id = x.Id,
                    Name = x.Name
                })
            })
            .AsQueryable();
}
