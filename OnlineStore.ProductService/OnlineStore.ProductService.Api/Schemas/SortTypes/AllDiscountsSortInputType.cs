using HotChocolate.Data.Sorting;
using OnlineStore.ProductService.Core.Handlers.GetAllDiscounts;

namespace OnlineStore.ProductService.Api.Schemas.SortTypes;

public class AllDiscountsSortInputType: SortInputType<GetAllDiscountsResponse>
{
    protected override void Configure(ISortInputTypeDescriptor<GetAllDiscountsResponse> descriptor)
    {
        descriptor.BindFieldsExplicitly();

        descriptor.Field(x => x.Id);
        descriptor.Field(x => x.Name);
        descriptor.Field(x => x.Percentage);
        descriptor.Field(x => x.ExpiryDate);
        descriptor.Field(x => x.IsDeleted);
        descriptor.Field(x => x.IsActive);

        base.Configure(descriptor);
    }
}
