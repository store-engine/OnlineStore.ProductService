using FluentValidation.TestHelper;
using OnlineStore.ProductService.Core.Handlers.CreateCategory;
using OnlineStore.ProductService.Core.Handlers.DeleteCategory;
using OnlineStore.ProductService.Core.Handlers.UpdateCategory;
using OnlineStore.ProductService.Core.Validators;

namespace OnlineStore.ProductService.UnitTests;

public class CategoryValidatorsTests
{
    private readonly CreateCategoryValidator _createValidator = new();
    private readonly DeleteCategoryValidator _deleteValidator = new();
    private readonly UpdateCategoryValidatorr _updateValidator = new();

    [Fact]
    public void CreateCategory_Should_Require_Name()
    {
        var result = _createValidator.TestValidate(new CreateCategoryRequest { Name = string.Empty });

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void CreateCategory_Should_Enforce_Name_Length()
    {
        var request = new CreateCategoryRequest { Name = new string('a', 51) };

        var result = _createValidator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void CreateCategory_Should_Enforce_Description_Length()
    {
        var request = new CreateCategoryRequest { Name = "Category", Description = new string('b', 201) };

        var result = _createValidator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void CreateCategory_Should_Accept_Valid_Request()
    {
        var request = new CreateCategoryRequest { Name = "Category", Description = "Description" };

        var result = _createValidator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void DeleteCategory_Should_Require_Id()
    {
        var result = _deleteValidator.TestValidate(new DeleteCategoryRequest { Id = Guid.Empty });

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void DeleteCategory_Should_Accept_Valid_Request()
    {
        var result = _deleteValidator.TestValidate(new DeleteCategoryRequest { Id = Guid.NewGuid() });

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void UpdateCategory_Should_Require_Id()
    {
        var result = _updateValidator.TestValidate(new UpdateCategoryRequest { Id = Guid.Empty, Name = "Category" });

        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void UpdateCategory_Should_Require_Name()
    {
        var result = _updateValidator.TestValidate(new UpdateCategoryRequest { Id = Guid.NewGuid(), Name = string.Empty });

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void UpdateCategory_Should_Enforce_Name_Length()
    {
        var result = _updateValidator.TestValidate(new UpdateCategoryRequest { Id = Guid.NewGuid(), Name = new string('c', 51) });

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void UpdateCategory_Should_Enforce_Description_Length()
    {
        var request = new UpdateCategoryRequest { Id = Guid.NewGuid(), Name = "Category", Description = new string('d', 201) };

        var result = _updateValidator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void UpdateCategory_Should_Accept_Valid_Request()
    {
        var request = new UpdateCategoryRequest { Id = Guid.NewGuid(), Name = "Category", Description = "Updated" };

        var result = _updateValidator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
    }
}