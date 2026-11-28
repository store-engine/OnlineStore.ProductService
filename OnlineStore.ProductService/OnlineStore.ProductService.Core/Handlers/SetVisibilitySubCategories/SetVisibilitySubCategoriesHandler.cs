using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Exceptions.Category;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.SetVisibilitySubCategories;

public class SetVisibilitySubCategoriesHandler: IRequestHandler<SetVisibilitySubCategoriesRequest, SetVisibilitySubCategoriesResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<SetVisibilitySubCategoriesHandler> _logger;

    public SetVisibilitySubCategoriesHandler(
               ILogger<SetVisibilitySubCategoriesHandler> logger,
                      IServiceProvider serviceProvider)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
    }

    public async Task<SetVisibilitySubCategoriesResponse> Handle(SetVisibilitySubCategoriesRequest request, CancellationToken cancellationToken)
    {
        var subCategories = _dbContext.SubCategories.Where(c => request.Ids.Contains(c.Id));

        if (subCategories.Count() != request.Ids.Length)
        {
            throw new SubCategoryNotFoundError("Sub Categories not found");
        }

        foreach (var subCategory in subCategories)
        {
            subCategory.IsPublic = request.IsPublic;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new SetVisibilitySubCategoriesResponse(true);
    }
}
