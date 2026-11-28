using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Abstractions;
using OnlineStore.ProductService.Core.Exceptions.Product;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.DeleteProduct;

public class DeleteProductHandler : IRequestHandler<DeleteProductRequest, DeleteProductResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<DeleteProductHandler> _logger;
    private readonly IShopAccessService _shopAccessService;

    public DeleteProductHandler(
        ILogger<DeleteProductHandler> logger,
        IServiceProvider serviceProvider,
        IShopAccessService shopAccessService)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
        _shopAccessService = shopAccessService;
    }

    public async Task<DeleteProductResponse> Handle(DeleteProductRequest request, CancellationToken cancellationToken)
    {
        var product = _dbContext.Products
                            .Include(x => x.Shop)
                            .FirstOrDefault(c => c.Id == request.Id && c.IsDeleted == false);

        if (product == null)
        {
            throw new ProductAlreadyDeletedError("Product already deleted");
        }

        await _shopAccessService.CheckAccess(product.Shop.Name);

        product.IsDeleted = true;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new DeleteProductResponse(true);
    }
}
