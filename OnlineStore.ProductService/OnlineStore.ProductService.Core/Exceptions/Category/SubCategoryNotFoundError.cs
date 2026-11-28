namespace OnlineStore.ProductService.Core.Exceptions.Category;

public class SubCategoryNotFoundError: BaseErrorException
{
    public SubCategoryNotFoundError(string message) : base(message)
    {
    }

    public override string ErrorCode => "SUB_CATEGORY_NOT_FOUND";
}
