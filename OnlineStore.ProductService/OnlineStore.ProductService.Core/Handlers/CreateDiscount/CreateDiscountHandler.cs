using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Abstractions;
using OnlineStore.ProductService.Core.Exceptions.Shop;
using OnlineStore.ProductService.Core.Handlers.CreateCategory;
using OnlineStore.ProductService.DataAccess;
using OnlineStore.ProductService.Models;

namespace OnlineStore.ProductService.Core.Handlers.CreateDiscount;

public class CreateDiscountHandler : IRequestHandler<CreateDiscountRequest, CreateDiscountResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<CreateDiscountHandler> _logger;
    private readonly IShopAccessService _shopAccessService;

    public CreateDiscountHandler(
        ILogger<CreateDiscountHandler> logger,
        IServiceProvider serviceProvider,
        IShopAccessService shopAccessService)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
        _shopAccessService = shopAccessService;
    }

    public async Task<CreateDiscountResponse> Handle(CreateDiscountRequest request, CancellationToken cancellationToken)
    {
        var shop = _dbContext.Shops.SingleOrDefault(c => c.Name == request.ShopName);
        if (shop == null)
        {
            throw new ShopNotFoundError($"Shop with name {request.ShopName} not found");
        }

        await _shopAccessService.CheckAccess(request.ShopName);

        var discount = _dbContext.Discounts.SingleOrDefault(d => d.Name == request.Name && d.IsDeleted == false);
        if (discount != null)
        {
            throw new Exception("Discount already exists");
        }

        var result = await _dbContext.Discounts.AddAsync(new Discount
        {
            ShopId = shop.Id,
            Shop = shop,
            Name = request.Name,
            Percentage = request.Percentage,
            ExpiryDate = request.ExpiryDate,
            IsActive = request.IsActive
        }, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);

        // Add your logic here
        return new CreateDiscountResponse(result.Entity.Id.ToString());
    }
}
