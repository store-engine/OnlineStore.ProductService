namespace OnlineStore.ProductService.Core.Exceptions.Permission;

public class PermissionError: BaseErrorException
{
    public PermissionError(string message) : base(message)
    {
    }

    public override string ErrorCode => "PERMISSION_ERROR";
}
