using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Abstractions;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.RemoveProductFromDiscount;

public class RemoveProductFromDiscountHandler: IRequestHandler<RemoveProductFromDiscountRequest, RemoveProductFromDiscountResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<RemoveProductFromDiscountHandler> _logger;
    private readonly IShopAccessService _shopAccessService;

    public RemoveProductFromDiscountHandler(
        ILogger<RemoveProductFromDiscountHandler> logger,
        IServiceProvider serviceProvider,
        IShopAccessService shopAccessService)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
        _shopAccessService = shopAccessService;
    }
    public async Task<RemoveProductFromDiscountResponse> Handle(RemoveProductFromDiscountRequest request, CancellationToken cancellationToken)
    {
        var discount = _dbContext.Discounts.SingleOrDefault(x => x.Id == request.DiscountId && x.IsDeleted == false);
        if (discount == null)
        {
            _logger.LogError($"Discount with id {request.DiscountId} not found");
            throw new Exception($"Discount with id {request.DiscountId} not found");
        }

        await _shopAccessService.CheckAccess(discount.Shop.Name);

        if (discount.Products == null)
        {
            _logger.LogError($"Product with id {request.ProductId} does not exist in discount with id {request.DiscountId}");
            throw new Exception($"Product with id {request.ProductId} does not exist in discount with id {request.DiscountId}");
        }

        var product = _dbContext.Products.SingleOrDefault(x => x.Id == request.ProductId && x.IsDeleted == false);
        if (product == null)
        {
            _logger.LogError($"Product with id {request.ProductId} not found");
            throw new Exception($"Product with id {request.ProductId} not found");
        }

        if (!discount.Products.Any(x => x.Id == request.ProductId))
        {
            _logger.LogError($"Product with id {request.ProductId} does not exist in discount with id {request.DiscountId}");
            throw new Exception($"Product with id {request.ProductId} does not exist in discount with id {request.DiscountId}");
        }

        discount.Products.Remove(product);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new RemoveProductFromDiscountResponse(true);
    }
}
