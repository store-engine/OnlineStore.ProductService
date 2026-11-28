using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Abstractions;
using OnlineStore.ProductService.Core.Exceptions.Shop;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.GetAllDiscounts;

public class GetAllDiscountsHandler: IRequestHandler<GetAllDiscountsRequest, IQueryable<GetAllDiscountsResponse>>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<GetAllDiscountsHandler> _logger;
    private readonly IShopAccessService _shopAccessService;

    public GetAllDiscountsHandler(
        ILogger<GetAllDiscountsHandler> logger,
        IServiceProvider serviceProvider,
        IShopAccessService shopAccessService)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
        _shopAccessService = shopAccessService;
    }

    public async Task<IQueryable<GetAllDiscountsResponse>> Handle(GetAllDiscountsRequest request, CancellationToken cancellationToken)
    {
        var shop = _dbContext.Shops.SingleOrDefault(c => c.Name == request.ShopName);
        if (shop == null)
        {
            throw new ShopNotFoundError($"Shop with name {request.ShopName} not found");
        }

        await _shopAccessService.CheckAccess(request.ShopName);

        return _dbContext.Discounts
            .Where(x => x.Shop.Name == request.ShopName)
            .Select(x => new GetAllDiscountsResponse
            {
                Id = x.Id,
                Name = x.Name,
                Percentage = x.Percentage,
                ExpiryDate = x.ExpiryDate,
                IsDeleted = x.IsDeleted,
                IsActive = x.IsActive
            })
            .AsQueryable();
    }

}
