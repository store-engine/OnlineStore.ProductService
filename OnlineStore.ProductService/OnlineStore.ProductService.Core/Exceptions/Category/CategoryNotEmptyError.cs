
namespace OnlineStore.ProductService.Core.Exceptions.Category;

public class CategoryNotEmptyError: BaseErrorException
{
    public CategoryNotEmptyError(string message) : base(message)
    {
    }

    public override string ErrorCode => "CATEGORY_NOT_EMPTY";
}
