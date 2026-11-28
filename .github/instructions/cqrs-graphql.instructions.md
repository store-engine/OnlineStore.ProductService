---
applyTo: "OnlineStore.ProductService/OnlineStore.ProductService.Core/Handlers/**,OnlineStore.ProductService/OnlineStore.ProductService.Api/Schemas/**"
---

# CQRS Handler & GraphQL Schema Conventions

## Adding a new Command or Query

1. Create a folder `Core/Handlers/<OperationName>/` with three files:
   - `<OperationName>Request.cs` — implements `IRequest<TResponse>`
   - `<OperationName>Response.cs` — plain DTO
   - `<OperationName>Handler.cs` — implements `IRequestHandler<TRequest, TResponse>`
2. Resolve `ProductDbContext` via `IServiceScopeFactory` (see existing handlers).
3. Add a validator in `Core/Validators/` using FluentValidation `AbstractValidator<TRequest>`.
4. Throw typed exceptions from `Core/Exceptions/` on business rule violations — `GraphQLErrorFilter` maps these to GraphQL errors.

## Adding a new GraphQL operation

- **Query**: Add a method to the relevant `Api/Schemas/Queries/<Entity>Query.cs` and dispatch via `IMediator.Send(request)`.
- **Mutation**: Same pattern under `Api/Schemas/Mutations/<Entity>Mutation.cs`.
- Use `[UsePaging]`, `[UseFiltering]`, `[UseSorting]`, `[UseProjection]` decorators for collection endpoints.
- Register new Query/Mutation type extensions in `Api/Extensions/GraphQLServiceExtention.cs` with `.AddTypeExtension<T>()`.

## Soft delete rule

Never use `.Remove()` on EF entities. Set `IsDeleted = true` and call `SaveChangesAsync`.
