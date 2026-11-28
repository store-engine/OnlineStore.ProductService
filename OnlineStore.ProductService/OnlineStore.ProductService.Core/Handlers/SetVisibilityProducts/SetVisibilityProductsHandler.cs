using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Abstractions;
using OnlineStore.ProductService.Core.Exceptions.Product;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.SetVisibilityProducts;

public class SetVisibilityProductsHandler: IRequestHandler<SetVisibilityProductsRequest, SetVisibilityProductsResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<SetVisibilityProductsHandler> _logger;
    private readonly IShopAccessService _shopAccessService;

    public SetVisibilityProductsHandler(
        ILogger<SetVisibilityProductsHandler> logger,
        IServiceProvider serviceProvider,
        IShopAccessService shopAccessService)
    {
        _logger = logger;
        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
        _shopAccessService = shopAccessService;
    }

    public async Task<SetVisibilityProductsResponse> Handle(SetVisibilityProductsRequest request, CancellationToken cancellationToken)
    {
        var products = _dbContext.Products.Include(x => x.Shop).Where(c => request.Ids.Contains(c.Id)).ToList();

        if (products.Count != request.Ids.Length)
        {
            throw new ProductNotFoundError("Products not found");
        }

        var shopNames = products.Select(p => p.Shop.Name).Distinct();

        await _shopAccessService.CheckAccess(shopNames.ToList());

        foreach (var product in products)
        {
            product.IsPublic = request.isPublic;
        }

        await _dbContext.SaveChangesAsync();

        return new SetVisibilityProductsResponse(true);
    }
}
