using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Abstractions;
using OnlineStore.ProductService.Core.Exceptions.Shop;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.GetAllProducts;

public class CustomAttribute : Attribute
{
    public string Value { get; }

    public CustomAttribute(string value)
    {
        Value = value;
    }
}

public class GetAllProductsHandler : IRequestHandler<GetAllProductsRequest, IQueryable<GetAllProductsResponse>>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<GetAllProductsHandler> _logger;
    private readonly IShopAccessService _shopAccessService;

    public GetAllProductsHandler(
        ILogger<GetAllProductsHandler> logger,
        IServiceProvider serviceProvider,
        IShopAccessService shopAccessService)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
        _shopAccessService = shopAccessService;
    }

    public async Task<IQueryable<GetAllProductsResponse>> Handle(GetAllProductsRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("GetAllProductsHandler.Handle");

        var shop = _dbContext.Shops.SingleOrDefault(c => c.Name == request.ShopName);

        if (shop == null)
        {
            throw new ShopNotFoundError($"Shop with name {request.ShopName} not found");
        }

        await _shopAccessService.CheckAccess(request.ShopName);

        _logger.LogInformation("Access checked");

        return _dbContext.Products
            .Include(x => x.SubCategory)
            .Include(x => x.SubCategory.Category)
            .Include(x => x.Discount)
            .Include(x => x.Photos)
            .Include(x => x.Shop)
            .Where(x => x.ShopId == shop.Id && x.IsDeleted != true)
            .Select(x => new GetAllProductsResponse
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Price = x.Price,
                CategoryName = x.SubCategory.Category.Name,
                CategoryId = x.SubCategory.CategoryId,
                SubCategoryName = x.SubCategory.Name,
                SubCategoryId = x.SubCategoryId,
                IsDeleted = x.IsDeleted,
                IsPublic = x.IsPublic,
                Count = x.Count,
                Discount = x.Discount == null ? null : new AllProductsDiscount
                {
                    Id = x.Discount.Id,
                    Name = x.Discount.Name,
                    Percentage = x.Discount.Percentage,
                    ExpiryDate = x.Discount.ExpiryDate,
                    IsDeleted = x.Discount.IsDeleted,
                    IsActive = x.Discount.IsActive
                },
                Image = x.Photos == null ? string.Empty : x.Photos.SingleOrDefault(x => x.IsMain == true).Image,
                ShopName = x.Shop.Name
            })
            .AsQueryable();
    }
}
