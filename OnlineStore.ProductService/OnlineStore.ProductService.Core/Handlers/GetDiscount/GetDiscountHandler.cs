using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Abstractions;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.GetDiscount;

public class GetDiscountHandler: IRequestHandler<GetDiscountRequest, GetDiscountResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<GetDiscountHandler> _logger;
    private readonly IShopAccessService _shopAccessService;

    public GetDiscountHandler(
        ILogger<GetDiscountHandler> logger,
        IServiceProvider serviceProvider,
        IShopAccessService shopAccessService)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
        _shopAccessService = shopAccessService;
    }

    public async Task<GetDiscountResponse> Handle(GetDiscountRequest request, CancellationToken cancellationToken)
    {
        var discount = _dbContext.Discounts
            .FirstOrDefault(x => x.Id == request.Id);

        if (discount == null)
        {
            throw new Exception("Discount not found");
        }

        await _shopAccessService.CheckAccess(discount.Shop.Name);

        return new GetDiscountResponse
        {
            Id = discount.Id,
            Name = discount.Name,
            Percentage = discount.Percentage,
            ExpiryDate = discount.ExpiryDate,
            IsDeleted = discount.IsDeleted,
            IsActive = discount.IsActive
        };
    }
}
