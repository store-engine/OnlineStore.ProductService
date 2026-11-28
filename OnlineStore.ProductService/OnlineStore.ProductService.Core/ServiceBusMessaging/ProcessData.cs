using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using OnlineStore.CommonComponent.Kafka.Events.ShopEvents;
using OnlineStore.ProductService.Core.Abstractions;
using OnlineStore.ProductService.DataAccess;
using OnlineStore.ProductService.Models;

namespace OnlineStore.ProductService.Core.ServiceBusMessaging;

public class ProcessData : IProcessData
{
    private readonly Dictionary<string, Action<string>> payloadActions;
    private readonly ILogger<ProcessData> _logger;
    private readonly ProductDbContext _dbContext;

    public ProcessData(ILogger<ProcessData> logger, IServiceProvider serviceProvider)
    {
        payloadActions = new Dictionary<string, Action<string>>
        {
            { nameof(ShopEvent), (string json) => OnMessageReceived(JsonConvert.DeserializeObject<ShopEvent>(json)) }
        };
        _logger = logger;
        var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>()
                .CreateScope();
        _dbContext = serviceScope.ServiceProvider.GetService<ProductDbContext>();
    }

    public void Handle(string jsonPayload, string typeName)
    {
        if (payloadActions.ContainsKey(typeName))
        {
            payloadActions[typeName](jsonPayload);
        }
    }

    private async Task OnMessageReceived(ShopEvent message)
    {
        _logger.LogInformation($"Handle shop with id {message.ShopId}");

        var shops = _dbContext.Shops.Where(c => c.Name == message.Name && c.Id != message.ShopId);

        if (shops.Count() > 0)
        {
            _dbContext.RemoveRange(shops);
        }

        var shop = _dbContext.Shops.SingleOrDefault(c => c.Id == message.ShopId);
        if (shop == null)
        {
            await _dbContext.Shops.AddAsync(new Shop
            {
                Id = message.ShopId,
                Name = message.Name,
                IsPublic = message.IsPublic,
                IsDeleted = message.IsDeleted
            });
        }
        else
        {
            shop.Name = message.Name;
            shop.IsPublic = message.IsPublic;
            shop.IsDeleted = message.IsDeleted;
        }

        await _dbContext.SaveChangesAsync();
    }
}
