namespace OnlineStore.ProductService.Core.Exceptions.Product;

public class ProductExistError: BaseErrorException
{
    public ProductExistError(string message) : base(message)
    {
    }

    public override string ErrorCode => "PRODUCT_EXIST";
}
