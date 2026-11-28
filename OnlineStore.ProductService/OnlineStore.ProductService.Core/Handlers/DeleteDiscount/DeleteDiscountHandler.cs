using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OnlineStore.ProductService.Core.Abstractions;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Core.Handlers.DeleteDiscount;

public class DeleteDiscountHandler: IRequestHandler<DeleteDiscountRequest, DeleteDiscountResponse>
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<DeleteDiscountHandler> _logger;
    private readonly IShopAccessService _shopAccessService;

    public DeleteDiscountHandler(
        ILogger<DeleteDiscountHandler> logger,
        IServiceProvider serviceProvider,
        IShopAccessService shopAccessService)
    {
        _logger = logger;

        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
        _shopAccessService = shopAccessService;
    }

    public async Task<DeleteDiscountResponse> Handle(DeleteDiscountRequest request, CancellationToken cancellationToken)
    {
        var discount = _dbContext.Discounts.SingleOrDefault(d => d.Id == request.Id && d.IsDeleted == false);
        if (discount == null)
        {
            throw new Exception("Discount not found");
        }

        await _shopAccessService.CheckAccess(discount.Shop.Name);

        discount.IsDeleted = true;

        await _dbContext.SaveChangesAsync();

        return new DeleteDiscountResponse(true);
    }
}
