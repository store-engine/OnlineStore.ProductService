using FluentValidation;
using OnlineStore.ProductService.Core.Handlers.UpdateCategory;

namespace OnlineStore.ProductService.Core.Validators;

public class UpdateCategoryValidatorr : AbstractValidator<UpdateCategoryRequest>
{
    public UpdateCategoryValidatorr()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Id is required");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required");

        RuleFor(x => x.Name)
            .MaximumLength(50)
            .WithMessage("Name must not exceed 50 characters");

        RuleFor(x => x.Description)
            .MaximumLength(200)
            .WithMessage("Description must not exceed 200 characters");
    }
}
