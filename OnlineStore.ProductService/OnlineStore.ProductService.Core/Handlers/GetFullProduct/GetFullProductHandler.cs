using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Abstractions;
using OnlineStore.ProductService.Core.Handlers.GetProduct;
using OnlineStore.ProductService.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace OnlineStore.ProductService.Core.Handlers.GetFullProduct;

public class GetFullProductHandler: IRequestHandler<GetFullProductRequest, GetFullProductResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<GetFullProductHandler> _logger;
    private readonly IShopAccessService _shopAccessService;

    public GetFullProductHandler(
        ILogger<GetFullProductHandler> logger,
        IServiceProvider serviceProvider,
        IShopAccessService shopAccessService)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
        _shopAccessService = shopAccessService;
    }

    public async Task<GetFullProductResponse> Handle(GetFullProductRequest request, CancellationToken cancellationToken)
    {
        var product = _dbContext.Products
            .Include(x => x.Shop)
            .Include(x => x.SubCategory)
            .Include(x => x.Discount)
            .Include(x => x.Photos)
            .FirstOrDefault(c => c.Id == request.Id);
        if (product == null)
        {
            throw new Exception("Product not found");
        }

        await _shopAccessService.CheckAccess(product.Shop.Name);

        return new GetFullProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            SubCategory = new ProductSubCategoryResponse
            {
                Id = product.SubCategory.Id,
                Name = product.SubCategory.Name,
                CategoryId = product.SubCategory.CategoryId
            },
            Discount = product.Discount == null ? null : new FullProductDiscount
            {
                Name = product.Discount.Name,
                Percentage = product.Discount.Percentage,
                ExpiryDate = product.Discount.ExpiryDate,
                IsDeleted = product.Discount.IsDeleted,
                IsActive = product.Discount.IsActive
            },
            Images = product.Photos == null ? null : product.Photos.Select(x => new FullProductImageResponse
            {
                Id = x.Id,
                Image = x.Image,
                IsMain = x.IsMain,
                Title = x.Title,
                IsDeleted = x.IsDeleted
            }),
            IsDeleted = product.IsDeleted,
            IsPublic = product.IsPublic,
            Count = product.Count
        };
    }
}
