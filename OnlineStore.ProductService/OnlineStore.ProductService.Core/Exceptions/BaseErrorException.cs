namespace OnlineStore.ProductService.Core.Exceptions;

public class BaseErrorException : Exception
{
    public BaseErrorException(string message) : base(message)
    {
    }

    public virtual string ErrorCode
    {
        get
        {
            return "DEFAULT";
        }
    }
}