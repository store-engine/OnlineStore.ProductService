using HotChocolate.Data.Filters;
using OnlineStore.ProductService.Core.Handlers.GetCategories;

namespace OnlineStore.ProductService.Api.Schemas.FilterTypes;

public class CategoriesFilterInputType : FilterInputType<GetCategoriesResponse>
{
    protected override void Configure(IFilterInputTypeDescriptor<GetCategoriesResponse> descriptor)
    {
        descriptor.BindFieldsExplicitly();
        descriptor.Field(c => c.Id);
        descriptor.Field(c => c.Name);
        descriptor.Field(c => c.Description);

        base.Configure(descriptor);
    }
}
