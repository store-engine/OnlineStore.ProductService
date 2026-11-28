namespace OnlineStore.ProductService.Core.Exceptions.Category;

public class CategoryExistError: BaseErrorException
{
    public CategoryExistError(string message) : base(message)
    {
    }

    public override string ErrorCode => "CATEGORY_EXIST";
}
