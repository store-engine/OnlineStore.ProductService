namespace OnlineStore.ProductService.Core.Exceptions.Product;

public class ProductNotFoundError: BaseErrorException
{
    public ProductNotFoundError(string message) : base(message)
    {
    }

    public override string ErrorCode => "PRODUCT_NOT_FOUND";
}
