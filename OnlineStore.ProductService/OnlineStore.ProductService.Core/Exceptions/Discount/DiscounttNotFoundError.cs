namespace OnlineStore.ProductService.Core.Exceptions.Discount;

public class DiscounttNotFoundError: BaseErrorException
{
    public DiscounttNotFoundError(string message) : base(message)
    {
    }

    public override string ErrorCode => "DISCOUNT_NOT_FOUND";
}
