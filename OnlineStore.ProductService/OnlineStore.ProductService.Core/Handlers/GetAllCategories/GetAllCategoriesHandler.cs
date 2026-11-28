using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Handlers.GetCategory;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.GetAllCategories;

public class GetAllCategoriesHandler : IRequestHandler<GetAllCategoriesRequest, IQueryable<GetAllCategoriesResponse>>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<GetAllCategoriesHandler> _logger;

    public GetAllCategoriesHandler(
        ILogger<GetAllCategoriesHandler> logger,
        IServiceProvider serviceProvider)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
    }

    public async Task<IQueryable<GetAllCategoriesResponse>> Handle(GetAllCategoriesRequest request, CancellationToken cancellationToken)
    {
        return _dbContext.Categories
            .Include(x => x.SubCategories)
            .Where(x => !x.IsDeleted)
            .Select(x => new GetAllCategoriesResponse
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                IsPublic = x.IsPublic,
                IsDeleted = x.IsDeleted,
                SubCategories = x.SubCategories.Where(c => !c.IsDeleted).Select(x => new GetSubCategoryResponse
                {
                    Id = x.Id,
                    Name = x.Name,
                    IsPublic = x.IsPublic
                })
            }).OrderBy(x => x.Name)
            .AsQueryable();
    }
}
