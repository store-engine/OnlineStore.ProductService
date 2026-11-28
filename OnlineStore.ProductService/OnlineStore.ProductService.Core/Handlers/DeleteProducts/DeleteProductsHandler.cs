using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Abstractions;
using OnlineStore.ProductService.Core.Exceptions.Product;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.DeleteProducts;

public class DeleteProductsHandler : IRequestHandler<DeleteProductsRequest, DeleteProductsResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<DeleteProductsHandler> _logger;
    private readonly IShopAccessService _shopAccessService;

    public DeleteProductsHandler(
        ILogger<DeleteProductsHandler> logger,
        IServiceProvider serviceProvider,
        IShopAccessService shopAccessService)
    {
        _logger = logger;
        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
        _shopAccessService = shopAccessService;
    }

    public async Task<DeleteProductsResponse> Handle(DeleteProductsRequest request, CancellationToken cancellationToken)
    {
        var products = _dbContext.Products.Include(x => x.Shop).Where(p => request.Ids.Contains(p.Id)).ToList();
        if (products.Count != request.Ids.Count())
        {
            throw new ProductNotFoundError("Some products not found");
        }

        var shopNames = products.Select(p => p.Shop.Name).Distinct();

        await _shopAccessService.CheckAccess(shopNames.ToList());

        foreach (var product in products)
        {
            product.IsDeleted = true;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new DeleteProductsResponse(true);
    }
}
