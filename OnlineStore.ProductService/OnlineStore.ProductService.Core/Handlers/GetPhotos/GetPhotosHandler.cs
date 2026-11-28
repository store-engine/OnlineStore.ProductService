using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.FeatureManagement;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.GetPhotos;

public class GetPhotosHandler : IRequestHandler<GetPhotosRequest, IQueryable<GetPhotosResponse>>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<GetPhotosHandler> _logger;
    private readonly IDistributedCache _distributedCache;
    private readonly IFeatureManager _featureManager;

    public GetPhotosHandler(
        ILogger<GetPhotosHandler> logger,
        IServiceProvider serviceProvider,
        IDistributedCache distributedCache,
        IFeatureManager featureManager
        )
    {
        _logger = logger;
        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>() 
                        ?? throw new ArgumentNullException(nameof(_dbContext));
        _distributedCache = distributedCache;
        _featureManager = featureManager;
    }

    public async Task<IQueryable<GetPhotosResponse>> Handle(GetPhotosRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("GetPhotosHandler.Handle");

        var images = new List<GetPhotosResponse>();

        var options = new DistributedCacheEntryOptions()
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
        };

        _logger.LogInformation($"request count {request.Ids.Count()}");

        foreach (var id in request.Ids)
        {
            var cashImage = await _featureManager.IsEnabledAsync(FeatureFlags.Redis) ? await _distributedCache.GetStringAsync($"photo_{id}", cancellationToken) : null;
            if (cashImage != null)
            {
                _logger.LogInformation($"cashImage found");
                images.Add(new GetPhotosResponse()
                {
                    Id = id,
                    Image = cashImage
                });
            }
            else
            {
                _logger.LogInformation($"cashImage not found");
                var dbImage = await _dbContext.Photos
                                                .Where(x => x.ProductId == id && x.Product.IsPublic && !x.Product.IsDeleted)
                                                .FirstOrDefaultAsync(x => x.IsMain);

                if (dbImage != null)
                {
                    images.Add(new GetPhotosResponse()
                    {
                        Id = id,
                        Image = dbImage.Image
                    });

                    if(await _featureManager.IsEnabledAsync(FeatureFlags.Redis))
                    {
                        await _distributedCache.SetStringAsync($"photo_{id}", dbImage.Image, options, cancellationToken);
                    }
                }
            }
        }

        _logger.LogInformation($"images count {images.Count}");

        return images.AsQueryable();
    }
}
