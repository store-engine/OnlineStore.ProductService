using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.GetProducts;

public class GetProductsHandler: IRequestHandler<GetProductsRequest, IQueryable<GetProductsResponse>>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<GetProductsHandler> _logger;

    public GetProductsHandler(
        ILogger<GetProductsHandler> logger,
        IServiceProvider serviceProvider)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>()
                        ?? throw new ArgumentNullException(nameof(_dbContext));
    }

    public async Task<IQueryable<GetProductsResponse>> Handle(GetProductsRequest request, CancellationToken cancellationToken) =>
        _dbContext.Products
            .Include(x => x.SubCategory)
            .Include(x => x.SubCategory.Category)
            .Include(x => x.Discount)
            .Include(x => x.Shop)
            .Where(c =>
                c.IsDeleted == false &&
                c.IsPublic == true &&
                c.Shop.IsPublic == true
            )
            .Select(x => new GetProductsResponse
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Price = x.Price,
                CategoryName = x.SubCategory.Category.Name,
                CategoryId = x.SubCategory.CategoryId,
                SubCategoryName = x.SubCategory.Name,
                SubCategoryId = x.SubCategoryId,
                Discount = x.Discount == null ? null : new ProductDiscountResponse
                {
                    Name = x.Discount.Name,
                    Percentage = x.Discount.Percentage,
                    ExpiryDate = x.Discount.ExpiryDate
                },
                //Image = x.Photos == null ? string.Empty : x.Photos.SingleOrDefault(x => x.IsMain == true).Image,
                ShopName = x.Shop.Name
            })
            .AsQueryable();
}
