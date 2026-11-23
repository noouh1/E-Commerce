# E-Commerce

A backend REST API for an e-commerce platform, built with ASP.NET Core 8 and a layered clean architecture. It covers the core shopping domain: products, categories, carts and cart items, plus JWT-based authentication.

## Tech stack

- ASP.NET Core 8 Web API, C#
- Entity Framework Core 8 on SQL Server, with automatic migrations on startup
- MediatR (CQRS-style commands/queries) with FluentValidation pipeline validation
- AutoMapper for entity-to-DTO mapping
- Ardalis.Specification for repository queries and pagination
- JWT authentication (access + refresh tokens) with BCrypt password hashing
- Swagger/OpenAPI, health checks, data seeding

## Architecture

The solution is split into four layers, each its own project:

| Project | Responsibility |
| --- | --- |
| `Project.Domain` | Entities, route constants, response/result types. No dependencies. |
| `Project.Application` | Features (commands, queries, handlers, validators, DTOs), abstractions, mapping profiles. |
| `Project.Infrastructure` | EF Core `ApplicationDbContext`, configurations, repositories, interceptors (soft delete), authentication, migrations, DI wiring. |
| `Project.Presentation` | Controllers, `Program.cs`, appsettings. The runnable web project. |

Requests flow Controller -> MediatR -> validation behavior -> handler -> repository/specification -> EF Core.

## Getting started

Prerequisites:

- .NET 8 SDK
- SQL Server (local or remote)

Setup:

1. Clone the repo.
2. Set your own configuration in `Project.Presentation/appsettings.Development.json` or user secrets:
   - `ConnectionStrings:Database`, your SQL Server connection string
   - `Jwt:Key`, your own signing key (at least 32 characters)
3. Run the API:

   ```bash
   dotnet run --project Project.Presentation
   ```

   Migrations apply automatically on startup, and the seeder inserts sample data.
4. Open Swagger UI at `https://localhost:<port>/swagger` (Development only).

## Tests

```bash
dotnet test
```

`Project.Tests` holds xUnit tests with Moq, currently covering the cart controller.

## Known limitations

- Test coverage is still thin (cart controller only).
- Google sign-in settings exist in appsettings but are not wired up.
- No Dockerfile or CI pipeline yet.
