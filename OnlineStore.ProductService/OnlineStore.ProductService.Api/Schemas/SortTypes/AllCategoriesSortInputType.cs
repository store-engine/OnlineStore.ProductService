using HotChocolate.Data.Sorting;
using OnlineStore.ProductService.Core.Handlers.GetAllCategories;

namespace OnlineStore.ProductService.Api.Schemas.SortTypes;

public class AllCategoriesSortInputType : SortInputType<GetAllCategoriesResponse>
{
    protected override void Configure(ISortInputTypeDescriptor<GetAllCategoriesResponse> descriptor)
    {
        descriptor.BindFieldsExplicitly();
        descriptor.Field(c => c.Id);
        descriptor.Field(c => c.Name);
        descriptor.Field(c => c.Description);
        descriptor.Field(c => c.IsDeleted);
        descriptor.Field(c => c.IsPublic);

        base.Configure(descriptor);
    }
}
