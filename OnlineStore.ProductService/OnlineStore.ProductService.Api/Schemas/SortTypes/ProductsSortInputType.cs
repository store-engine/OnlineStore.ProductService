using HotChocolate.Data.Sorting;
using OnlineStore.ProductService.Core.Handlers.GetProducts;

namespace OnlineStore.ProductService.Api.Schemas.SortTypes;

public class ProductsSortInputType: SortInputType<GetProductsResponse>
{
    protected override void Configure(ISortInputTypeDescriptor<GetProductsResponse> descriptor)
    {
        descriptor.BindFieldsExplicitly();
        descriptor.Field(c => c.Id);
        descriptor.Field(c => c.Name);
        descriptor.Field(c => c.Description);
        descriptor.Field(c => c.Price);
        descriptor.Field(c => c.CategoryName);
        descriptor.Field(c => c.Discount.Name);
        descriptor.Field(c => c.Discount.Percentage);

        base.Configure(descriptor);
    }
}
