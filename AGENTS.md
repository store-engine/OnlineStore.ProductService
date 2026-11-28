# OnlineStore.ProductService — Agent Instructions

## Project Overview

.NET 8 microservice exposing a **HotChocolate GraphQL API** for product catalog management within the OnlineStore platform. The service integrates with PostgreSQL, Redis, Kafka, and gRPC.

## Solution Structure

| Project | Role |
|---|---|
| `OnlineStore.ProductService.Api` | ASP.NET Core host — GraphQL schema, DI wiring, gRPC endpoints |
| `OnlineStore.ProductService.Core` | Business logic — MediatR handlers, validators, Kafka subscribers, services |
| `OnlineStore.ProductService.DataAccess` | EF Core `ProductDbContext`, migrations |
| `OnlineStore.ProductService.Models` | Plain model classes shared across all layers |

## Build & Run

```bash
# Build
dotnet build OnlineStore.ProductService/OnlineStore.ProductService.sln

# Run (requires env vars — see Environment Variables below)
dotnet run --project OnlineStore.ProductService/OnlineStore.ProductService.Api

# Docker Compose (recommended for local development)
docker-compose -f OnlineStore.ProductService/docker-compose.yml \
               -f OnlineStore.ProductService/docker-compose.override.yml up
```

## Database Migrations

Run from **Package Manager Console** with default project set to `OnlineStore.ProductService.DataAccess`:

```powershell
# Add a new migration
Add-Migration <MigrationName> -Context ProductDbContext -o Migrations

# Apply migrations manually
Update-Database -Context ProductDbContext
```

Migrations also run automatically on app startup via `db.Database.Migrate()` in `Program.cs`.

## Environment Variables

| Variable | Description |
|---|---|
| `ConnectionString` / `CONNECTION_STRING` | PostgreSQL connection string |
| `CORS_ORIGINS` | Semicolon-separated allowed origins |
| `RedisConnection` | Redis connection string |
| `KAFKA_BROKERS` | Kafka broker(s) (default: `kafka:9092`) |
| `SCHEMA_REGISTRY_URL` | Confluent schema registry URL |

> In development, fallback values come from `appsettings.Development.json`. Never commit real secrets — use user secrets (`UserSecretsId` is set in the Api `.csproj`).

## Architecture Conventions

### CQRS with MediatR

Every operation lives in its own folder under `Core/Handlers/<OperationName>/`:

```
Core/Handlers/CreateProduct/
    CreateProductRequest.cs    ← implements IRequest<CreateProductResponse>
    CreateProductResponse.cs
    CreateProductHandler.cs    ← implements IRequestHandler<TRequest, TResponse>
```

Follow this three-file pattern for every new command or query. Register nothing manually — handlers are discovered via `RegisterServicesFromAssembly`.

### GraphQL Schema (HotChocolate)

- **Queries**: `Api/Schemas/Queries/` — extend the root query type with `[ExtendObjectType]`
- **Mutations**: `Api/Schemas/Mutations/` — extend the root mutation type
- **Filter/Sort types**: `Api/Schemas/FilterTypes/` and `Api/Schemas/SortTypes/`
- GraphQL endpoint: `/graphql` (dev) or `/` (production)
- `AddFiltering()`, `AddSorting()`, and `AddProjections()` are globally enabled

### Extension Registration Pattern

Service registrations go in dedicated static extension methods in `Api/Extensions/`, not directly in `Program.cs`:

- `builder.SetGraphQL()` — HotChocolate
- `builder.SetAuthentication()` — JWT
- `builder.SetMediatR()` — MediatR + pipeline behaviors
- `builder.SetDBConfigs()` — EF Core / PostgreSQL
- `builder.AddKafkaService()` — Silverback/Kafka

Add new cross-cutting concerns by creating a new extension class in `Api/Extensions/`.

### Soft Delete

All entities use an `IsDeleted` boolean flag. Always filter `IsDeleted == false` in queries. Never hard-delete records.

### Data Access in Handlers

Handlers resolve `ProductDbContext` via `IServiceScopeFactory` (not constructor injection) to avoid scoped-lifetime issues:

```csharp
var scope = serviceProvider.GetRequiredService<IServiceScopeFactory>().CreateScope();
_dbContext = scope.ServiceProvider.GetService<ProductDbContext>();
```

### Package Versions

All NuGet package versions are **centrally managed** in `OnlineStore.ProductService/Directory.Packages.props`. Do not add `Version` attributes to individual `<PackageReference>` elements — add new versions only to `Directory.Packages.props`.

## Key Technologies

| Technology | Package / Version |
|---|---|
| GraphQL | HotChocolate 13.9.0 |
| CQRS | MediatR 12.2.0 |
| ORM | EF Core 8 + Npgsql (PostgreSQL) |
| Messaging | Silverback + Kafka (`OnlineStore.CommonComponent.Kafka`) |
| Cache | StackExchange.Redis |
| gRPC | protobuf-net.Grpc (code-first) |
| Auth | JWT Bearer + `OnlineStore.CommonComponent.Auth` |
| Validation | FluentValidation 11 |
| Feature Flags | Microsoft.FeatureManagement 3.5 |

## CI/CD

- **Azure Pipelines**: `azure-pipelines.yml` (PR) and `azure-pipelines-1.yml` (merge/deploy)
- **Jenkins**: `cicd/Jenkinsfile-Pull-Request` and `cicd/Jenkinsfile-Merge`
- Deployment target: Azure Container Registry → Azure Container Instances (see [README.md](README.md))

## HTTPS in Docker (local dev)

See [README.md](README.md) for the `dotnet dev-certs` steps required before running with HTTPS inside Docker.
