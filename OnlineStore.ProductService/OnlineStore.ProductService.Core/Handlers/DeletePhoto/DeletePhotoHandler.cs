using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.FeatureManagement;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.ProductService.Core.Abstractions;
using OnlineStore.ProductService.Core.Exceptions.Photo;
using OnlineStore.ProductService.Core.Exceptions.Product;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.DeletePhoto;

public class DeletePhotoHandler: IRequestHandler<DeletePhotoRequest, DeletePhotoResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<DeletePhotoHandler> _logger;
    private readonly IShopAccessService _shopAccessService;
    private readonly IDistributedCache _distributedCache;
    private readonly IFeatureManager _featureManager;

    public DeletePhotoHandler(
        ILogger<DeletePhotoHandler> logger,
        IServiceProvider serviceProvider,
        IShopAccessService shopAccessService,
        IDistributedCache distributedCache,
        IFeatureManager featureManager)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
        _shopAccessService = shopAccessService;
        _distributedCache = distributedCache;
        _featureManager = featureManager;
    }

    public async Task<DeletePhotoResponse> Handle(DeletePhotoRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation($"Delete photo with id {request.Id} for product {request.ProductId}");

        var product = _dbContext.Products
                            .Include(x => x.Shop)
                            .Include(x => x.Photos)
                            .FirstOrDefault(c => c.Id == request.ProductId);

        if (product == null)
        {
            _logger.LogInformation("Product with id {ProductId} not found", request.ProductId);
            throw new ProductNotFoundError("Product not found");
        }

        await _shopAccessService.CheckAccess(product.Shop.Name);

        if (product.Photos == null)
        {
            _logger.LogInformation("Product with id {ProductId} does not have any photo", request.ProductId);
            throw new PhotoNotFoundError("Product does not have any photo");
        }

        var photo = product.Photos.FirstOrDefault(p => p.Id == request.Id);

        if (photo == null)
        {
            _logger.LogInformation("Photo with id {PhotoId} not found", request.Id);
            throw new PhotoNotFoundError("Photo not found");
        }

        product.Photos.Remove(photo);

        if(photo.IsMain)
        {
            if (await _featureManager.IsEnabledAsync(FeatureFlags.Redis))
            {
                await _distributedCache.RemoveAsync($"photo_{product.Id}", cancellationToken);
            }

            var mainPhoto = product.Photos.FirstOrDefault();
            if(mainPhoto != null)
            {
                mainPhoto.IsMain = true;
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Photo with id {PhotoId} deleted successfully", request.Id);

        return new DeletePhotoResponse(true);
    }
}
