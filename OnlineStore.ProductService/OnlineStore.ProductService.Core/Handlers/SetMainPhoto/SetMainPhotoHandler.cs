using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Abstractions;
using OnlineStore.ProductService.Core.Exceptions.Photo;
using OnlineStore.ProductService.Core.Exceptions.Product;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.SetMainPhoto;

public class SetMainPhotoHandler : IRequestHandler<SetMainPhotoRequest, SetMainPhotoResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<SetMainPhotoHandler> _logger;
    private readonly IShopAccessService _shopAccessService;

    public SetMainPhotoHandler(
        ILogger<SetMainPhotoHandler> logger,
        IServiceProvider serviceProvider,
        IShopAccessService shopAccessService)
    {
        _logger = logger;
        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
        _shopAccessService = shopAccessService;
    }

    public async Task<SetMainPhotoResponse> Handle(SetMainPhotoRequest request, CancellationToken cancellationToken)
    {
        var product = _dbContext.Products.SingleOrDefault(c => c.Id == request.ProductId);

        if (product == null)
        {
            throw new ProductNotFoundError("Product not found");
        }

        await _shopAccessService.CheckAccess(product.Shop.Name);

        var photo = product.Photos.SingleOrDefault(p => p.Id == request.PhotoId);

        if (photo == null)
        {
            throw new PhotoNotFoundError("Photo not found");
        }

        if (photo.IsMain)
        {
            return new SetMainPhotoResponse(true);
        }

        var mainPhoto = product.Photos.SingleOrDefault(p => p.IsMain);
        if (mainPhoto == null)
        {
            photo.IsMain = true;
        }
        else
        {
            mainPhoto.IsMain = false;
            photo.IsMain = true;
        }

        await _dbContext.SaveChangesAsync();

        return new SetMainPhotoResponse(true);
    }
}
