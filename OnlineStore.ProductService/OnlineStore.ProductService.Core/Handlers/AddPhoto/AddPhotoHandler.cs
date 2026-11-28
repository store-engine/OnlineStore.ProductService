using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.FeatureManagement;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.ProductService.Core.Abstractions;
using OnlineStore.ProductService.Core.Exceptions.Product;
using OnlineStore.ProductService.DataAccess;
using OnlineStore.ProductService.Models;

namespace OnlineStore.ProductService.Core.Handlers.AddPhoto;

public class AddPhotoHandler: IRequestHandler<AddPhotoRequest, AddPhotoResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<AddPhotoHandler> _logger;
    private readonly IShopAccessService _shopAccessService;
    private readonly IDistributedCache _distributedCache;
    private readonly IFeatureManager _featureManager;

    public AddPhotoHandler(
        ILogger<AddPhotoHandler> logger,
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

    public async Task<AddPhotoResponse> Handle(AddPhotoRequest request, CancellationToken cancellationToken)
    {
        var options = new DistributedCacheEntryOptions()
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
        };

        var product = _dbContext.Products
                        .Include(x => x.Shop)
                        .FirstOrDefault(c => c.Id == request.ProductId);

        if (product == null)
        {
            throw new ProductNotFoundError($"Product with id = {request.ProductId} not found");
        }

        await _shopAccessService.CheckAccess(product.Shop.Name);
                
        if (product.Photos == null)
        {
            product.Photos = new List<Photo>();
        }

        var isMainPhoto = product.Photos.Count == 0;

        product.Photos.Add(new Photo
        {
            Title = request.Title,
            Image = request.Image,
            Product = product,
            IsMain = isMainPhoto
        });

        if (await _featureManager.IsEnabledAsync(FeatureFlags.Redis) && isMainPhoto)
        {
            await _distributedCache.SetStringAsync($"photo_{product.Id}", request.Image, options, cancellationToken);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AddPhotoResponse(product.Photos.Last().Id.ToString());
    }
}
