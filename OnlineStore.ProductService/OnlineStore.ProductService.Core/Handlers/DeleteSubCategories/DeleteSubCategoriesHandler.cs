using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Exceptions.Category;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.DeleteSubCategories;

public class DeleteSubCategoriesHandler: IRequestHandler<DeleteSubCategoriesRequest, DeleteSubCategoriesResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<DeleteSubCategoriesHandler> _logger;

    public DeleteSubCategoriesHandler(
               ILogger<DeleteSubCategoriesHandler> logger,
                      IServiceProvider serviceProvider)
    {
        _logger = logger;
        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
    }

    public async Task<DeleteSubCategoriesResponse> Handle(DeleteSubCategoriesRequest request, CancellationToken cancellationToken)
    {
        var subCategories = _dbContext.SubCategories.Where(c => request.Ids.Contains(c.Id)).ToList();
        if (subCategories.Count != request.Ids.Count())
        {
            throw new SubCategoryNotFoundError("Some sub categories not found");
        }

        foreach (var subCategory in subCategories)
        {
            subCategory.IsDeleted = true;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new DeleteSubCategoriesResponse(true);
    }
}
