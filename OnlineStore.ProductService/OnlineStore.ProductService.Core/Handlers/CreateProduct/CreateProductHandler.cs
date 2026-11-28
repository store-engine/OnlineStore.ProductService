using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Abstractions;
using OnlineStore.ProductService.Core.Exceptions.Category;
using OnlineStore.ProductService.DataAccess;
using OnlineStore.ProductService.Models;
using OnlineStore.ProductService.Core.Exceptions.Shop;

namespace OnlineStore.ProductService.Core.Handlers.CreateProduct;

public class CreateProductHandler : IRequestHandler<CreateProductRequest, CreateProductResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<CreateProductHandler> _logger;
    private readonly IShopAccessService _shopAccessService;

    public CreateProductHandler(
        ILogger<CreateProductHandler> logger,
        IServiceProvider serviceProvider,
        IShopAccessService shopAccessService
        )
    {
        _logger = logger;
        _shopAccessService = shopAccessService;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
    }

    public async Task<CreateProductResponse> Handle(CreateProductRequest request, CancellationToken cancellationToken)
    {
        var shop = _dbContext.Shops.SingleOrDefault(c => c.Name == request.ShopName);
        if (shop == null)
        {
            throw new ShopNotFoundError($"Shop with name {request.ShopName} not found");
        }

        await _shopAccessService.CheckAccess(request.ShopName);

        var subCategory = _dbContext.SubCategories.SingleOrDefault(c => c.Id == request.SubCategoryId && c.IsDeleted == false);

        if (subCategory == null)
        {
            throw new CategoryNotFoundError($"SubCategory with id = {request.SubCategoryId} not found");
        }

        var result = await _dbContext.Products.AddAsync(new Product
        {
            ShopId = shop.Id,
            Shop = shop,
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            SubCategoryId = request.SubCategoryId,
            SubCategory = subCategory
        }, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new CreateProductResponse(result.Entity.Id.ToString());
    }
}