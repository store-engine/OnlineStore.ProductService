using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using OnlineStore.CommonComponent.Auth;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.ProductService.Core.Exceptions.Category;
using OnlineStore.ProductService.Core.Exceptions.Permission;
using OnlineStore.ProductService.Core.Handlers.CreateCategory;
using OnlineStore.ProductService.Core.Handlers.DeleteCategory;
using OnlineStore.ProductService.Core.Handlers.GetAllCategories;
using OnlineStore.ProductService.Core.Handlers.GetCategory;
using OnlineStore.ProductService.Core.Handlers.UpdateCategory;
using OnlineStore.ProductService.DataAccess;
using OnlineStore.ProductService.Models;
using System.Security.Claims;
using Testcontainers.PostgreSql;

namespace OnlineStore.ProductService.IntegrationTests;

public sealed class PostgreSqlContainerFixture : IAsyncLifetime
{
    public PostgreSqlContainer Container { get; } = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .WithDatabase("product_service_tests")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    public async Task InitializeAsync() => await Container.StartAsync();

    public async Task DisposeAsync() => await Container.DisposeAsync();
}

public class CategoryHandlersIntegrationTests : IClassFixture<PostgreSqlContainerFixture>
{
    private readonly PostgreSqlContainerFixture _fixture;

    public CategoryHandlersIntegrationTests(PostgreSqlContainerFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task CreateCategory_Should_Persist_New_Category()
    {
        using var provider = CreateServiceProvider();
        await ResetDatabaseAsync(provider);

        var userId = Guid.NewGuid();
        var handler = new CreateCategoryHandler(
            NullLogger<CreateCategoryHandler>.Instance,
            provider,
            CreateAuthUserService(userId, UserRoles.Admin));

        var response = await handler.Handle(new CreateCategoryRequest
        {
            Name = "Beverages",
            Description = "Drinks"
        }, CancellationToken.None);

        Assert.False(string.IsNullOrWhiteSpace(response.result));

        var category = await ReadDbAsync(provider, db => db.Categories.SingleAsync());
        Assert.Equal("Beverages", category.Name);
        Assert.Equal("Drinks", category.Description);
        Assert.Equal(userId, category.CreatedBy);
    }

    [Fact]
    public async Task CreateCategory_Should_Throw_When_Name_Already_Exists()
    {
        using var provider = CreateServiceProvider();
        await ResetDatabaseAsync(provider);

        await SeedCategoryAsync(provider, "Beverages", Guid.NewGuid());

        var handler = new CreateCategoryHandler(
            NullLogger<CreateCategoryHandler>.Instance,
            provider,
            CreateAuthUserService(Guid.NewGuid(), UserRoles.Admin));

        await Assert.ThrowsAsync<CategoryExistError>(() => handler.Handle(
            new CreateCategoryRequest { Name = "Beverages", Description = "Duplicate" },
            CancellationToken.None));
    }

    [Fact]
    public async Task UpdateCategory_Should_Update_Category_For_Admin()
    {
        using var provider = CreateServiceProvider();
        await ResetDatabaseAsync(provider);

        var category = await SeedCategoryAsync(provider, "Beverages", Guid.NewGuid());

        var handler = new UpdateCategoryHandler(
            NullLogger<UpdateCategoryHandler>.Instance,
            provider,
            CreateAuthUserService(Guid.NewGuid(), UserRoles.Admin));

        await handler.Handle(new UpdateCategoryRequest
        {
            Id = category.Id,
            Name = "Cold Drinks",
            Description = "Updated"
        }, CancellationToken.None);

        var updated = await ReadDbAsync(provider, db => db.Categories.SingleAsync(x => x.Id == category.Id));
        Assert.Equal("Cold Drinks", updated.Name);
        Assert.Equal("Updated", updated.Description);
    }

    [Fact]
    public async Task UpdateCategory_Should_Throw_When_User_Has_No_Permission()
    {
        using var provider = CreateServiceProvider();
        await ResetDatabaseAsync(provider);

        var category = await SeedCategoryAsync(provider, "Beverages", Guid.NewGuid());

        var handler = new UpdateCategoryHandler(
            NullLogger<UpdateCategoryHandler>.Instance,
            provider,
            CreateAuthUserService(Guid.NewGuid(), UserRoles.User));

        await Assert.ThrowsAsync<PermissionError>(() => handler.Handle(
            new UpdateCategoryRequest { Id = category.Id, Name = "Cold Drinks", Description = "Updated" },
            CancellationToken.None));
    }

    [Fact]
    public async Task UpdateCategory_Should_Throw_When_Name_Already_Exists()
    {
        using var provider = CreateServiceProvider();
        await ResetDatabaseAsync(provider);

        var first = await SeedCategoryAsync(provider, "Beverages", Guid.NewGuid());
        await SeedCategoryAsync(provider, "Snacks", Guid.NewGuid());

        var handler = new UpdateCategoryHandler(
            NullLogger<UpdateCategoryHandler>.Instance,
            provider,
            CreateAuthUserService(Guid.NewGuid(), UserRoles.Manager));

        await Assert.ThrowsAsync<CategoryExistError>(() => handler.Handle(
            new UpdateCategoryRequest { Id = first.Id, Name = "Snacks", Description = "Duplicate name" },
            CancellationToken.None));
    }

    [Fact]
    public async Task DeleteCategory_Should_Soft_Delete_For_Creator()
    {
        using var provider = CreateServiceProvider();
        await ResetDatabaseAsync(provider);

        var creatorId = Guid.NewGuid();
        var category = await SeedCategoryAsync(provider, "Beverages", creatorId);

        var handler = new DeleteCategoryHandler(
            NullLogger<DeleteCategoryHandler>.Instance,
            provider,
            CreateAuthUserService(creatorId, UserRoles.Admin));

        var response = await handler.Handle(new DeleteCategoryRequest { Id = category.Id }, CancellationToken.None);

        Assert.True(response.result);
        var deleted = await ReadDbAsync(provider, db => db.Categories.SingleAsync(x => x.Id == category.Id));
        Assert.True(deleted.IsDeleted);
    }

    [Fact]
    public async Task GetCategory_Should_Return_Category_With_SubCategories()
    {
        using var provider = CreateServiceProvider();
        await ResetDatabaseAsync(provider);

        var category = await SeedCategoryWithSubCategoriesAsync(provider, "Beverages", "Tea", "Coffee");

        var handler = new GetCategoryHandler(
            NullLogger<GetCategoryHandler>.Instance,
            provider);

        var result = await handler.Handle(new GetCategoryRequest { Id = category.Id }, CancellationToken.None);

        Assert.Equal("Beverages", result.Name);
        Assert.Equal(2, result.SubCategories?.Count());
        Assert.Contains(result.SubCategories!, x => x.Name == "Tea");
        Assert.Contains(result.SubCategories!, x => x.Name == "Coffee");
    }

    [Fact]
    public async Task GetAllCategories_Should_Filter_Deleted_And_Order_By_Name()
    {
        using var provider = CreateServiceProvider();
        await ResetDatabaseAsync(provider);

        await SeedCategoriesForListAsync(provider);

        var handler = new GetAllCategoriesHandler(
            NullLogger<GetAllCategoriesHandler>.Instance,
            provider);

        var result = await handler.Handle(new GetAllCategoriesRequest(), CancellationToken.None);
        var categories = result.ToList();

        Assert.Equal(2, categories.Count);
        Assert.Equal("Bakery", categories[0].Name);
        Assert.Equal("Beverages", categories[1].Name);
        Assert.Single(categories[1].SubCategories!);
        Assert.Equal("Tea", categories[1].SubCategories!.Single().Name);
    }

    private ServiceProvider CreateServiceProvider()
    {
        var services = new ServiceCollection();
        services.AddDbContext<ProductDbContext>(options => options.UseNpgsql(_fixture.Container.GetConnectionString()));
        return services.BuildServiceProvider();
    }

    private static AuthUserService CreateAuthUserService(Guid userId, params string[] roles)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Email, "user@test.local"),
            new("userId", userId.ToString())
        };

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var identity = new ClaimsIdentity(claims, "TestAuthType");
        var context = new DefaultHttpContext { User = new ClaimsPrincipal(identity) };

        return new AuthUserService(new HttpContextAccessor { HttpContext = context });
    }

    private static async Task ResetDatabaseAsync(IServiceProvider provider)
    {
        using var scope = provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProductDbContext>();
        await db.Database.EnsureDeletedAsync();
        await db.Database.EnsureCreatedAsync();
    }

    private static async Task<Category> SeedCategoryAsync(IServiceProvider provider, string name, Guid createdBy)
    {
        using var scope = provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProductDbContext>();
        var category = new Category
        {
            Name = name,
            Description = $"{name} description",
            CreatedBy = createdBy,
            IsDeleted = false,
            IsPublic = true
        };

        db.Categories.Add(category);
        await db.SaveChangesAsync();
        return category;
    }

    private static async Task<Category> SeedCategoryWithSubCategoriesAsync(IServiceProvider provider, string categoryName, params string[] subCategories)
    {
        using var scope = provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProductDbContext>();
        var category = new Category
        {
            Name = categoryName,
            Description = $"{categoryName} description",
            CreatedBy = Guid.NewGuid(),
            IsDeleted = false,
            IsPublic = true
        };
        category.SubCategories = subCategories.Select(name => new SubCategory
        {
            Name = name,
            Description = $"{name} description",
            IsDeleted = false,
            IsPublic = true,
            Category = category
        }).ToList();

        db.Categories.Add(category);
        await db.SaveChangesAsync();
        return category;
    }

    private static async Task SeedCategoriesForListAsync(IServiceProvider provider)
    {
        using var scope = provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProductDbContext>();

        var beverages = new Category
        {
            Name = "Beverages",
            Description = "Drinks",
            CreatedBy = Guid.NewGuid(),
            IsDeleted = false,
            IsPublic = true
        };
        beverages.SubCategories = new List<SubCategory>
        {
            new() { Name = "Tea", Description = "Hot", IsDeleted = false, IsPublic = true, Category = beverages },
            new() { Name = "Hidden", Description = "Hidden", IsDeleted = true, IsPublic = false, Category = beverages }
        };

        var bakery = new Category
        {
            Name = "Bakery",
            Description = "Bread",
            CreatedBy = Guid.NewGuid(),
            IsDeleted = false,
            IsPublic = true
        };

        var deleted = new Category
        {
            Name = "Removed",
            Description = "Removed",
            CreatedBy = Guid.NewGuid(),
            IsDeleted = true,
            IsPublic = false
        };

        db.Categories.AddRange(beverages, bakery, deleted);
        await db.SaveChangesAsync();
    }

    private static async Task<T> ReadDbAsync<T>(IServiceProvider provider, Func<ProductDbContext, Task<T>> action)
    {
        using var scope = provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProductDbContext>();
        return await action(db);
    }
}