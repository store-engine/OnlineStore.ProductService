using OnlineStore.ProductService.Api.Constants;
using OnlineStore.ProductService.Api.Errors;
using OnlineStore.ProductService.Api.Schemas.Mutations;
using OnlineStore.ProductService.Api.Schemas.Queries;

namespace OnlineStore.ProductService.Api.Extensions;

public static class GraphQLServiceExtension
{
    public static void SetGraphQL(this WebApplicationBuilder builder)
    {
        builder.Services
            .AddGraphQLServer()
            .AddQueryType(q => q.Name(ServiceConstants.CommonQueryType))
                .AddTypeExtension<CategoryQuery>()
                .AddTypeExtension<ProductQuery>()
                .AddTypeExtension<DiscountQuery>()
            .AddMutationType(q => q.Name(ServiceConstants.CommonMMutationType))
                .AddTypeExtension<CategoryMutation>()
                .AddTypeExtension<ProductMutation>()
                .AddTypeExtension<DiscountMutation>()
            .AddFiltering()
            .AddSorting()
            .AddProjections()
            .AddAuthorization()
            .AddInMemorySubscriptions()
            .AddErrorFilter<GraphQLErrorFilter>();
    }
}
