namespace OnlineStore.ProductService.Core.Exceptions.Product;

public class ProductAlreadyDeletedError : BaseErrorException
{
    public ProductAlreadyDeletedError(string message) : base(message)
    {
    }

    public override string ErrorCode => "PRODUCT_ALREADY_DELETED";
}
