using HotChocolate.Data.Sorting;
using OnlineStore.ProductService.Core.Handlers.GetAllProducts;

namespace OnlineStore.ProductService.Api.Schemas.SortTypes;

public class AllProductsSortInputType: SortInputType<GetAllProductsResponse>
{
    protected override void Configure(ISortInputTypeDescriptor<GetAllProductsResponse> descriptor)
    {
        descriptor.BindFieldsExplicitly();
        descriptor.Field(c => c.Id);
        descriptor.Field(c => c.Name);
        descriptor.Field(c => c.Description);
        descriptor.Field(c => c.Price);
        descriptor.Field(c => c.CategoryName);
        descriptor.Field(c => c.Image);

        base.Configure(descriptor);
    }
}
