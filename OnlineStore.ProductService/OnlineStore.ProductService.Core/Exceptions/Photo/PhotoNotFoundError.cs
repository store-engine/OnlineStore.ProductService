namespace OnlineStore.ProductService.Core.Exceptions.Photo;

public class PhotoNotFoundError: BaseErrorException
{
    public PhotoNotFoundError(string message) : base(message)
    {
    }

    public override string ErrorCode => "PHOTO_NOT_FOUND";
}
