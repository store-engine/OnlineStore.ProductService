using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.Extensions.Logging;
using OnlineStore.CommonComponent.Auth;
using OnlineStore.CommonComponent.Grpc.Contracts.ShopAccess;
using OnlineStore.ProductService.Core.Abstractions;
using OnlineStore.ProductService.Core.Exceptions.Permission;
using ProtoBuf.Grpc.Client;

namespace OnlineStore.ProductService.Core.Services;

public class ShopAccessService: IShopAccessService
{
    private readonly ILogger<ShopAccessService> _logger;
    private readonly AuthUserService _authService;

    public ShopAccessService(ILogger<ShopAccessService> logger,
        AuthUserService authService)
    {
        _logger = logger;
        _authService = authService;
    }

    public async Task CheckAccess(string shopName)
    {
        await CheckAccess(new List<string> { shopName });
    }

    public async Task CheckAccess(List<string> shopNames)
    {
        _logger.LogInformation("ShopAccessService.CheckAccess");
        var authUser = _authService.AuthUser;

        try
        {
            // This switch must be set before creating the GrpcChannel/HttpClient.
            AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);

            var httpHandler = new HttpClientHandler();
            // Return `true` to allow certificates that are untrusted/invalid
            httpHandler.ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

            using var channel = GrpcChannel.ForAddress(GetMNG_URL(), new GrpcChannelOptions { HttpHandler = httpHandler });

            //using var channel = GrpcChannel.ForAddress("https://localhost:7003/");
            var client = channel.CreateGrpcService<IGreeterShopAccess>();

            _logger.LogInformation("ShopAccessService.CheckAccess: GetAccessAsync");

            var reply = await client.GetAccessAsync(
                new ShopAccessRequest { Shops = shopNames, UserId = authUser.UserId });

            if (!reply.IsAccessAllowed)
            {
                throw new PermissionError("Access denied");
            }
        }
        catch (RpcException ex)
        //when (ex.StatusCode == StatusCode.PermissionDenied)
        {
            _logger.LogError("ShopAccessService.CheckAccess: RpcException: " + ex.Message);

            throw;
            //throw new PermissionError("Access denied");
        }
        catch (Exception ex)
        {
            _logger.LogError("ShopAccessService.CheckAccess: Exception: " + ex.Message);

            throw;
        }
    }

    private string GetMNG_URL()
        => Environment.GetEnvironmentVariable("MNG_GRPC_URL");
}
