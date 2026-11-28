using MediatR;
using OnlineStore.ProductService.Core.Handlers.CreateCategory;
using OnlineStore.ProductService.Core.Mediatr;
using System.Reflection;

namespace OnlineStore.ProductService.Api.Extensions;

public static class MediatRConfigurator
{
    public static void SetMediatR(this WebApplicationBuilder builder)
    {
        builder.Services.AddMediatR(x => x.RegisterServicesFromAssembly(typeof(CreateCategoryResponse).GetTypeInfo().Assembly));
        builder.Services.AddSingleton<IMediator, Mediator>();
        builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(GenericPipelineBehavior<,>));
    }
}