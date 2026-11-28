using HotChocolate.Data.Filters;
using OnlineStore.ProductService.Core.Handlers.GetProducts;

namespace OnlineStore.ProductService.Api.Schemas.FilterTypes;

public class ProductsFilterInputType: FilterInputType<GetProductsResponse>
{
    protected override void Configure(IFilterInputTypeDescriptor<GetProductsResponse> descriptor)
    {
        descriptor.BindFieldsExplicitly();
        descriptor.Field(c => c.Id);
        descriptor.Field(c => c.Name);
        descriptor.Field(c => c.Price);
        descriptor.Field(c => c.CategoryId);
        descriptor.Field(c => c.CategoryName);
        descriptor.Field(c => c.ShopName);
        descriptor.Field(c => c.SubCategoryId);

        base.Configure(descriptor);
    }
}
