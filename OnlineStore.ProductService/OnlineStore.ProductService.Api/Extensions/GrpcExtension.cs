using Grpc.Net.Client;
using OnlineStore.CommonComponent.Grpc.Contracts.ShopAccess;
using ProtoBuf.Grpc.Client;

namespace OnlineStore.ProductService.Api.Extensions;

public static class GrpcExtension
{
    public static void AddGrpc(this IServiceCollection services)
    {
        //services.AddGrpcClient<Greeter.GreeterClient>(options =>
        //{
        //    options.Address = new Uri("https://localhost:7022");
        //});

        //services.AddScoped<IGreeterGrpcService, GreeterGrpcService>();
    }
}
