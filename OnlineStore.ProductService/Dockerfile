#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
#EXPOSE 5002
#EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["OnlineStore.ProductService.Api/OnlineStore.ProductService.Api.csproj", "OnlineStore.ProductService.Api/"]
COPY ["OnlineStore.ProductService.Core/OnlineStore.ProductService.Core.csproj", "OnlineStore.ProductService.Core/"]
COPY ["OnlineStore.ProductService.DataAccess/OnlineStore.ProductService.DataAccess.csproj", "OnlineStore.ProductService.DataAccess/"]
COPY ["OnlineStore.ProductService.Models/OnlineStore.ProductService.Models.csproj", "OnlineStore.ProductService.Models/"]
COPY NuGet.config .
RUN dotnet restore "./OnlineStore.ProductService.Api/OnlineStore.ProductService.Api.csproj"
COPY . .
WORKDIR "/src/OnlineStore.ProductService.Api"
RUN dotnet build "./OnlineStore.ProductService.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./OnlineStore.ProductService.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
#EXPOSE 5002
#EXPOSE 7002
EXPOSE 8080
ENTRYPOINT ["dotnet", "OnlineStore.ProductService.Api.dll"]