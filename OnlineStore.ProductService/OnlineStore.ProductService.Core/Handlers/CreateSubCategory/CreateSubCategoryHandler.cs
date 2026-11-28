using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Exceptions.Category;
using OnlineStore.ProductService.DataAccess;
using OnlineStore.ProductService.Models;

namespace OnlineStore.ProductService.Core.Handlers.CreateSubCategory;

public class CreateSubCategoryHandler : IRequestHandler<CreateSubCategoryRequest, CreateSubCategoryResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<CreateSubCategoryHandler> _logger;

    public CreateSubCategoryHandler(
               ILogger<CreateSubCategoryHandler> logger,
                      IServiceProvider serviceProvider)
    {
        _logger = logger; 
        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
    }

    public async Task<CreateSubCategoryResponse> Handle(CreateSubCategoryRequest request, CancellationToken cancellationToken)
    {
        var category = await _dbContext.Categories.SingleOrDefaultAsync(x => x.Id == request.CategoryId);
        if (category == null)
        {
            throw new CategoryNotFoundError("Category not found");
        }

        var subCategory = await _dbContext.SubCategories.SingleOrDefaultAsync(x => x.Name == request.Name);
        if (subCategory != null)
        {
            throw new SubCategoryExistError($"SubCategory with name {request.Name} already exists");
        }

        var newSubCategory = new SubCategory
        {
            Name = request.Name,
            CategoryId = request.CategoryId,
            Category = category
        };

        var result = await _dbContext.SubCategories.AddAsync(newSubCategory, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new CreateSubCategoryResponse(result.Entity.Id.ToString());
    }
}
