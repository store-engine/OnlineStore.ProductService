using OnlineStore.ProductService.Core.Exceptions;

namespace OnlineStore.ProductService.Api.Errors;

public class GraphQLErrorFilter : IErrorFilter
{
    public IError OnError(IError error)
    {
        if (error.Exception != null)
        {
            var exception = error.Exception as BaseErrorException;
            return ErrorBuilder.New()
                .SetMessage(exception?.Message ?? string.Empty)
                .SetCode(exception?.ErrorCode)
                .Build();
        }
        else
        {
            return error;
        }
    }
}
