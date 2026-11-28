namespace OnlineStore.ProductService.Core.Exceptions.Category;

public class SubCategoryExistError: BaseErrorException
{
    public SubCategoryExistError(string message) : base(message)
    {
    }

    public override string ErrorCode => "SUB_CATEGORY_EXIST";
}
