using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Handlers.GetProducts;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.GetProduct;

public class GetProductHandler: IRequestHandler<GetProductRequest, ProductResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<GetProductHandler> _logger;

    public GetProductHandler(
        ILogger<GetProductHandler> logger,
        IServiceProvider serviceProvider)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
    }

    public Task<ProductResponse> Handle(GetProductRequest request, CancellationToken cancellationToken)
    {
        var product = _dbContext.Products
            .Include(x => x.SubCategory)
            .Include(x => x.Discount)
            .Include(x => x.Photos)
            .FirstOrDefault(c => c.Id == request.Id && c.IsDeleted == false && c.IsPublic == true && c.Shop.IsPublic == true);
        if (product == null)
        {
            throw new Exception("Product not found");
        }

        return Task.FromResult(new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            SubCategory = new ProductSubCategoryResponse
            {
                Id = product.SubCategory.Id,
                Name = product.SubCategory.Name,
                CategoryId = product.SubCategory.CategoryId
            },
            Discount = product.Discount == null ? null : new ProductDiscountResponse
            {
                Name = product.Discount.Name,
                Percentage = product.Discount.Percentage,
                ExpiryDate = product.Discount.ExpiryDate
            },
            Images = product.Photos == null ? null : product.Photos.Where(x => x.IsDeleted == false).Select(x => new ProductImageResponse
            {
                Id = x.Id,
                Image = x.Image,
                IsMain = x.IsMain,
                Title = x.Title
            })
        });
    }    
}
