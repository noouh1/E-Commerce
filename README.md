# E-Commerce API

A REST backend for an online store, built with ASP.NET Core 8 and a layered clean architecture.
It covers products, categories, carts, cart items and orders, with JWT authentication and per-user cart ownership.

The API is a portfolio project: the code is meant to be read as well as run. Every endpoint is
documented in Swagger, the database is created from EF Core migrations, and `dotnet test` runs the unit tests.

## Stack

- ASP.NET Core 8 Web API, C#
- Entity Framework Core 8 on SQL Server, snake_case naming, migrations applied on startup
- MediatR (commands and queries) with a FluentValidation pipeline behavior
- AutoMapper for entity-to-DTO mapping
- Ardalis.Specification for queries and pagination
- JWT bearer authentication (BCrypt password hashing, signed access tokens)
- Swagger/OpenAPI with a Bearer token button, health checks, global exception handling

## Architecture

Four projects, one direction of dependencies:

| Project | Responsibility |
| --- | --- |
| `Project.Domain` | Entities, route constants, response and pagination types. No dependencies. |
| `Project.Application` | Features (commands, queries, handlers, validators, DTOs), abstractions, mapping profiles, pipeline behaviors. |
| `Project.Infrastructure` | EF Core `ApplicationDbContext`, entity configurations, repositories, interceptors, JWT user store, migrations, DI wiring. |
| `Project.Presentation` | Controllers, `Program.cs`, authentication setup, exception handling, appsettings. The runnable web project. |
| `Project.Tests` | xUnit + Moq tests for controllers, handlers and validators. |

Request flow:

```
Controller -> MediatR -> ValidationPipelineBehavior -> Handler
           -> Specification -> Repository -> EF Core -> SQL Server
```

Every controller action returns a `Response<T>` envelope (`data`, `message`, `status`, `statusCode`),
and `BaseController` maps that status code onto the HTTP response, so the API speaks both HTTP
status codes and a consistent JSON body.

## Endpoints

Base route: `/Api/V1`.

| Method | Route | Auth | Description |
| --- | --- | --- | --- |
| POST | `/Api/V1/Auth/register` | anonymous | Create a user and return a JWT |
| POST | `/Api/V1/Auth/login` | anonymous | Log in and return a JWT |
| GET | `/Api/V1/Products?name=&categoryId=&pageNumber=&pageSize=` | anonymous | Paged product list |
| GET | `/Api/V1/Products/{id}` | anonymous | One product |
| POST | `/Api/V1/Products` | Bearer | Create a product |
| PUT | `/Api/V1/Products/{id}` | Bearer | Update a product |
| DELETE | `/Api/V1/Products/{id}` | Bearer | Soft-delete a product |
| GET | `/Api/V1/Categories?name=&pageNumber=&pageSize=` | anonymous | Paged category list |
| GET | `/Api/V1/Categories/{id}` | anonymous | One category |
| POST/PUT/DELETE | `/Api/V1/Categories/...` | Bearer | Create, update, soft-delete |
| POST | `/Api/V1/Carts` | Bearer | Create a cart for the current user |
| GET | `/Api/V1/Carts?pageNumber=&pageSize=` | Bearer | The current user's carts, with items and totals |
| GET | `/Api/V1/Carts/{id}` | Bearer | One cart (owner only) |
| DELETE | `/Api/V1/Carts/{id}` | Bearer | Delete a cart (owner only) |
| POST | `/Api/V1/CartItems` | Bearer | Add a product to a cart |
| GET | `/Api/V1/CartItems?cartId=&pageNumber=&pageSize=` | Bearer | Items in one of your carts |
| PUT | `/Api/V1/CartItems/{id}` | Bearer | Change the quantity of a line |
| DELETE | `/Api/V1/CartItems/{id}` | Bearer | Remove a line |
| POST | `/Api/V1/Orders` | Bearer | Place an order from one of your carts |
| GET | `/Api/V1/Orders?pageNumber=&pageSize=` | Bearer | The current user's orders |
| GET | `/Api/V1/Orders/{id}` | Bearer | One order (owner only) |

`GET /health` reports the SQL Server health check.

## Authentication

Register or log in, then send the token as `Authorization: Bearer <token>`.
Tokens are signed with `Jwt:Key`, validated on every request (issuer, audience, lifetime, signature),
and expire after `Jwt:ExpiresInMinutes` (60 by default).

Cart ownership comes from the token's user id. A client can never pass someone else's user id,
and reading or changing a cart that belongs to another user returns `403`.

```bash
curl -X POST https://localhost:5001/Api/V1/Auth/register \
  -H 'Content-Type: application/json' \
  -d '{"name":"Abdo","email":"abdo@example.com","password":"Passw0rd!"}'

curl https://localhost:5001/Api/V1/Products?pageNumber=1\&pageSize=5
```

## Run it

### With Docker (API + SQL Server)

```bash
docker compose up --build
```

The API listens on `http://localhost:8080`, Swagger is at `http://localhost:8080/swagger`.
Compose passes the connection string and JWT key as environment variables; the SQL Server
container keeps its data in the `mssql-data` volume.

### With the .NET SDK

Prerequisites: .NET 8 SDK and a SQL Server instance.

1. Set the connection string in `Project.Presentation/appsettings.Development.json`
   (or user secrets) under `ConnectionStrings:Database`.
2. Set a JWT signing key of at least 32 characters under `Jwt:Key`. The development
   settings contain a placeholder key that is not meant for anything but local runs.
3. Run:

   ```bash
   dotnet run --project Project.Presentation
   ```

Migrations are applied on startup, and the database is seeded with four categories and thirty-five
demo products, so Swagger has something to show immediately. Seeding runs in Development, or in
another environment when `Database:SeedOutsideDevelopment` is set; `Database:Seed=false` turns it off.
Swagger is enabled in Development at `/swagger`.

## Tests

```bash
dotnet test
```

21 tests currently cover:

- the cart controller's `GetById` regression (it used to return every cart),
- adding a cart item: price comes from the product, stock limits are enforced, another user's cart is refused, existing lines are merged,
- updating a cart item: the line total is recalculated,
- placing an order: the order is built from the cart lines at the price the server holds, stock is
  taken down for every line, and the cart is cleared,
- an order that cannot go through: a quantity above stock or an empty cart is rejected and the cart is
  left alone, another user's cart is refused, and a missing cart returns not found,
- the order controller's `Place` and `GetById` actions,
- product validation: positive price, known category, valid input.

## Design notes

- **Prices are server-side.** `CartItem.UnitPrice` is copied from `Product.Price` when the line is
  created; the request only carries a quantity. A client cannot set its own price.
- **Totals are derived.** `CartItem.TotalPrice` is recalculated whenever the quantity changes, and a
  cart's total is summed from its lines.
- **Stock is checked.** Adding or increasing a line above `Product.StockQuantity` returns `400`.
- **Counts are honest.** List endpoints count with a filter-only specification, so `totalRecords`
  is the full result size rather than the size of the current page.
- **Errors are consistent.** A global exception handler turns unhandled errors into
  `ProblemDetails`, including SQL Server constraint violations, deadlocks and timeouts.
- **Soft delete.** Products are filtered by a query filter on `IsDeleted`; deletes do not remove rows.

## Known limitations

- There is no payment step: an order is placed from a cart and its stock is taken in one
  transaction, but nothing is charged, and shipping, delivery status and cancellation do not exist yet.
- Access tokens only. Refresh tokens, roles and an admin policy are not implemented, so any
  authenticated user can create products.
- No integration tests against a real SQL Server; the tests use mocks and run without a database.

## License

No license file yet. Ask the repository owner before reusing the code.
