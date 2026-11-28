using FluentValidation;
using OnlineStore.ProductService.Core.Handlers.DeleteCategory;

namespace OnlineStore.ProductService.Core.Validators;

public class DeleteCategoryValidator : AbstractValidator<DeleteCategoryRequest>
{
    public DeleteCategoryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Id is required");
    }
}
