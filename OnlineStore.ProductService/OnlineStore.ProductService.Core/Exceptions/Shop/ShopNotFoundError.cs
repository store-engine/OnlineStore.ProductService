namespace OnlineStore.ProductService.Core.Exceptions.Shop;

public class ShopNotFoundError: BaseErrorException
{
    public ShopNotFoundError(string message) : base(message)
    {
    }

    public override string ErrorCode => "SHOP_NOT_FOUND";
}