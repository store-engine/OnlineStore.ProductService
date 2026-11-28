using HotChocolate.Data.Sorting;
using OnlineStore.ProductService.Core.Handlers.GetCategories;

namespace OnlineStore.ProductService.Api.Schemas.SortTypes;

public class CategoriesSortInputType : SortInputType<GetCategoriesResponse>
{
    protected override void Configure(ISortInputTypeDescriptor<GetCategoriesResponse> descriptor)
    {
        descriptor.BindFieldsExplicitly();
        descriptor.Field(c => c.Id);
        descriptor.Field(c => c.Name);
        descriptor.Field(c => c.Description);

        base.Configure(descriptor);
    }
}
