namespace OnlineStore.ProductService.Api.Constants;

public class ServiceConstants
{
    public const string ServiceBane = "product-service";
    public const string GraphQLPath = $"/api/{ServiceBane}/graphql";
    public const string GraphPrefix = "Product";
    public const string CommonQueryType = $"{GraphPrefix}Query";
    public const string CommonMMutationType = $"{GraphPrefix}Mutation";
}
