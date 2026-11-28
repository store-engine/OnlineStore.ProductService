namespace OnlineStore.ProductService.Core.Exceptions.Category;

public class CategoryNotFoundError: BaseErrorException
{
    public CategoryNotFoundError(string message) : base(message)
    {
    }

    public override string ErrorCode => "CATEGORY_NOT_FOUND";
}
