using HotChocolate.Data.Filters;
using OnlineStore.ProductService.Core.Handlers.GetAllCategories;

namespace OnlineStore.ProductService.Api.Schemas.FilterTypes;

public class AllCategoriesFilterInputType : FilterInputType<GetAllCategoriesResponse>
{
    protected override void Configure(IFilterInputTypeDescriptor<GetAllCategoriesResponse> descriptor)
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
