using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Abstractions;
using OnlineStore.ProductService.DataAccess;
using OnlineStore.ProductService.Models;

namespace OnlineStore.ProductService.Core.Handlers.AddProductToDiscount;

public class AddProductToDiscountHandler: IRequestHandler<AddProductToDiscountRequest, AddProductToDiscountResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<AddProductToDiscountHandler> _logger;
    private readonly IShopAccessService _shopAccessService;

    public AddProductToDiscountHandler(
        ILogger<AddProductToDiscountHandler> logger,
        IServiceProvider serviceProvider,
        IShopAccessService shopAccessService)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
        _shopAccessService = shopAccessService;
    }

    public async Task<AddProductToDiscountResponse> Handle(AddProductToDiscountRequest request, CancellationToken cancellationToken)
    {
        var discount = _dbContext.Discounts.FirstOrDefault(x => x.Id == request.DiscountId && x.IsDeleted == false);
        if (discount == null)
        {
            _logger.LogError($"Discount with id {request.DiscountId} not found");
            throw new Exception($"Discount with id {request.DiscountId} not found");
        }

        var product = _dbContext.Products
                        .Include(x => x.Shop)
                        .FirstOrDefault(x => x.Id == request.ProductId && x.IsDeleted == false);
        if (product == null)
        {
            _logger.LogError($"Product with id {request.ProductId} not found");
            throw new Exception($"Product with id {request.ProductId} not found");
        }

        await _shopAccessService.CheckAccess(product.Shop.Name);

        if (product.Discount != null)
        {
            _logger.LogError($"Product with id {request.ProductId} already has a discount");
            throw new Exception($"Product with id {request.ProductId} already has a discount");
        }

        if (discount.Products == null)
        {
               discount.Products = new List<Product>();
        }

        if (discount.Products.Any(x => x.Id == request.ProductId))
        {
            _logger.LogError($"Product with id {request.ProductId} already exists in discount with id {request.DiscountId}");
            throw new Exception($"Product with id {request.ProductId} already exists in discount with id {request.DiscountId}");
        }

        discount.Products.Add(product);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AddProductToDiscountResponse(true); 

    }
}
