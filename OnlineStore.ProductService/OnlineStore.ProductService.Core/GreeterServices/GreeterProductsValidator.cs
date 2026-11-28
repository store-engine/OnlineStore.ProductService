using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.CommonComponent.Grpc.Contracts.ProductsValidator;
using OnlineStore.ProductService.DataAccess;
using ProtoBuf.Grpc;

namespace OnlineStore.ProductService.Core.GreeterServices;

public class GreeterProductsValidator : IGreeterProductsValidator
{
    private readonly ILogger<GreeterProductsValidator> _logger;
    private readonly ProductDbContext _dbContext;

    public GreeterProductsValidator(
        ILogger<GreeterProductsValidator> logger,
        IServiceProvider serviceProvider)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
    }

    public Task<ProductsValidatorResponse> ValidateAsync(ProductsValidatorRequest request, CallContext context = default)
    {
        var response = new ProductsValidatorResponse
        {
            ValidList = new List<ProductItem>(),
            InvalidList = new List<Guid>(),
            TotalCost = 0
        };

        foreach (var product in request.Products)
        {
            var dbProduct = _dbContext.Products.FirstOrDefault(x => x.Id == product.Id && x.IsDeleted == false && x.IsPublic == true);

            if (dbProduct == null)
            {
                response.InvalidList.Add(product.Id);
                continue;
            }

            response.ValidList.Add(new ProductItem
            {
                Id = dbProduct.Id,
                Count = product.Count,
                Price = dbProduct.Price,
                ShopId = dbProduct.ShopId
            });
            response.TotalCost += dbProduct.Price * product.Count;
        }

        return Task.FromResult(response);
    }
}
