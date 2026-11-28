namespace OnlineStore.ProductService.Core.Services;

public class ShopAccessResponse
{
    public ResponseData Data { get; set; }
}

public class ResponseData
{
    public AccessRespone CheckAccessToShop { get; set; }
}

public class AccessRespone
{
    public bool HasAccess { get; set; }
}