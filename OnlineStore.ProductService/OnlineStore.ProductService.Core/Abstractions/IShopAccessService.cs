namespace OnlineStore.ProductService.Core.Abstractions;

public interface IShopAccessService
{
    public Task CheckAccess(string shopName);
    public Task CheckAccess(List<string> shopNames);
}
