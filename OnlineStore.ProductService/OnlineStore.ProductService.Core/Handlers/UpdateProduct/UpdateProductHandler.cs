using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Abstractions;
using OnlineStore.ProductService.Core.Exceptions.Category;
using OnlineStore.ProductService.Core.Exceptions.Discount;
using OnlineStore.ProductService.Core.Exceptions.Product;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.UpdateProduct;

public  class UpdateProductHandler: IRequestHandler<UpdateProductRequest, UpdateProductResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<UpdateProductHandler> _logger;
    private readonly IShopAccessService _shopAccessService;

    public UpdateProductHandler(
        ILogger<UpdateProductHandler> logger,
        IServiceProvider serviceProvider,
        IShopAccessService shopAccessService)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
        _shopAccessService = shopAccessService;
    }

    public async Task<UpdateProductResponse> Handle(UpdateProductRequest request, CancellationToken cancellationToken)
    {
        var product = _dbContext.Products.Include(x => x.Shop).FirstOrDefault(c => c.Id == request.Id);
        
        if (product == null)
        {
            throw new ProductNotFoundError("Product not found");
        }

        await _shopAccessService.CheckAccess(product.Shop.Name);

        var subCategory = _dbContext.SubCategories.FirstOrDefault(c => c.Id == request.SubCategoryId && c.IsDeleted == false);

        if (subCategory == null)
        {
            throw new CategoryNotFoundError("SubCategory not found");
        }

        if (request.DiscountId != null)
        {
            var discount = _dbContext.Discounts.FirstOrDefault(c => c.Id == request.DiscountId);

            if (discount == null)
            {
                throw new DiscounttNotFoundError("Discount not found");
            }

            product.Discount = discount;
            product.DiscountId = request.DiscountId;
        }

        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.SubCategoryId = request.SubCategoryId;
        product.SubCategory = subCategory;
        product.IsPublic = request.IsPublic;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new UpdateProductResponse(request);
    }
}
    //{
    //    return _dbContext.Products.Any(e => e.Name == name && e.Id != id);
    //}
}
