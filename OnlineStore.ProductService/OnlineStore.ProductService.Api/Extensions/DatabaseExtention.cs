using Microsoft.EntityFrameworkCore;
using OnlineStore.ProductService.DataAccess;

namespace OnlineStore.ProductService.Api.Extensions;

public static class DatabaseExtension
{
    public static void SetDBConfigs(this WebApplicationBuilder builder)
    {
        var postgressConnString = Environment.GetEnvironmentVariable("ConnectionString");
        var connectionEnvVar = Environment.GetEnvironmentVariable("CONNECTION_STRING");
        if (string.IsNullOrEmpty(postgressConnString))
        {
            if (!string.IsNullOrEmpty(connectionEnvVar))
            {
                postgressConnString = connectionEnvVar;
            }
            else
            {
                postgressConnString = builder.Configuration.GetConnectionString("ConnectionString");
            }
        }

        builder.Services.AddDbContext<ProductDbContext>(options => options.UseNpgsql(postgressConnString));
        //builder.Services.AddDbContext<ProductDbContext>(options => options.UseSqlServer(connectionEnvVar));
    }
}
