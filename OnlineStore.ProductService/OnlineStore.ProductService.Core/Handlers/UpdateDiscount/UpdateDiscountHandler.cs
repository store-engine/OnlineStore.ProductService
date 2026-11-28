using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Abstractions;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.UpdateDiscount;

public class UpdateDiscountHandler: IRequestHandler<UpdateDiscountRequest, UpdateDiscountResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<UpdateDiscountHandler> _logger;
    private readonly IShopAccessService _shopAccessService;

    public UpdateDiscountHandler(
        ILogger<UpdateDiscountHandler> logger,
        IServiceProvider serviceProvider,
        IShopAccessService shopAccessService)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
        _shopAccessService = shopAccessService;
    }
    public async Task<UpdateDiscountResponse> Handle(UpdateDiscountRequest request, CancellationToken cancellationToken)
    {
        var discount = _dbContext.Discounts.SingleOrDefault(d => d.Id == request.Id && d.IsDeleted == false);
        if (discount == null)
        {
            throw new Exception("Discount not found");
        }

        await _shopAccessService.CheckAccess(discount.Shop.Name);

        discount.Name = request.Name;
        discount.Percentage = request.Percentage;
        discount.ExpiryDate = request.ExpiryDate;
        discount.IsActive = request.IsActive;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new UpdateDiscountResponse(request);
    }
}
