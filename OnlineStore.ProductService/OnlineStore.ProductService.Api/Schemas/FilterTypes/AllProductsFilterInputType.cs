using HotChocolate.Data.Filters;
using OnlineStore.ProductService.Core.Handlers.GetAllProducts;

namespace OnlineStore.ProductService.Api.Schemas.FilterTypes;

public class AllProductsFilterInputType: FilterInputType<GetAllProductsResponse>
{
    protected override void Configure(IFilterInputTypeDescriptor<GetAllProductsResponse> descriptor)
    {
        descriptor.BindFieldsExplicitly();
        descriptor.Field(c => c.Id);
        descriptor.Field(c => c.Name);
        descriptor.Field(c => c.Description);
        descriptor.Field(c => c.Price);
        descriptor.Field(c => c.CategoryName);
        descriptor.Field(c => c.CategoryId);
        descriptor.Field(c => c.Discount);
        descriptor.Field(c => c.Image);

        base.Configure(descriptor);
    }
}
