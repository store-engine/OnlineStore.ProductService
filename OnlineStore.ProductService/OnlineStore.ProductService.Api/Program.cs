using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.FeatureManagement;
using OnlineStore.CommonComponent.Auth;
using OnlineStore.ProductService.Api.Constants;
using OnlineStore.ProductService.Api.Extensions;
using OnlineStore.ProductService.Core.Abstractions;
using OnlineStore.ProductService.Core.GreeterServices;
using OnlineStore.ProductService.Core.ServiceBusMessaging;
using OnlineStore.ProductService.Core.Services;
using OnlineStore.ProductService.DataAccess;
using ProtoBuf.Grpc.Server;

namespace OnlineStore.ProductService.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddFeatureManagement(builder.Configuration.GetSection("FeatureFlags"));

            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: MyAllowSpecificOrigins,
                                  builder =>
                                  {
                                      var origins = Environment.GetEnvironmentVariable("CORS_ORIGINS")?.Split(';');
                                      builder.WithOrigins(origins)
                                            .AllowAnyHeader()
                                            .AllowAnyMethod();
                                  });
            });

            builder.SetGraphQL();
            builder.SetAuthentication();
            builder.SetMediatR();
            builder.Services.AddFluentValidationAutoValidation();

            builder.SetDBConfigs();
            builder.AddKafkaService();

            builder.Services.AddCodeFirstGrpc();

            builder.Services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            builder.Services.AddTransient<AuthUserService>();
            builder.Services.AddTransient<IShopAccessService, ShopAccessService>();

            builder.Services.AddTransient<IProcessData, ProcessData>();

            builder.Services.AddStackExchangeRedisCache(options =>
            {
                var connection = Environment.GetEnvironmentVariable("RedisConnection");
                options.Configuration = connection;
            });

            var app = builder.Build();

            app.UseCors(MyAllowSpecificOrigins);
            app.UseWebSockets();

            if (app.Environment.IsDevelopment())
            {
                app.MapGraphQL(ServiceConstants.GraphQLPath);
            }
            else
            {
                app.MapGraphQL("/");
            }

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ProductDbContext>();
                db.Database.Migrate();
            }

            //grpc
            app.MapGrpcService<GreeterProductsValidator>();
            app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

            app.Run();
        }
    }
}
