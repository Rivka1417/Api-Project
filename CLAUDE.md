# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

ASP.NET Core Web API (.NET 10) for a small store (users, products, categories, orders), backed by SQL Server via EF Core, with a static HTML/JS front end in `MyStore/wwwroot`. Tests are in `MyStore.Tests` (see Testing below).

## Commands

```bash
dotnet build MyStore.slnx              # build all projects
dotnet run --project MyStore           # run the API (http://localhost:5227, https://localhost:7029)
dotnet test MyStore.slnx               # run all tests (integration tests need local SQL Server)
dotnet test MyStore.slnx --filter "FullyQualifiedName~UnitTests"   # unit tests only, no database
```

- In Development, Swagger UI is served at `/swagger` (backed by `/openapi/v1.json`).
- `MyStore/MyStore.http` contains sample HTTP requests.
- The DB connection string is `ConnectionStrings:home` in `MyStore/appsettings.json` (Windows auth to a local SQL Server, database `my_store`). The schema is database-first; there are no EF migrations.

## Database access (MCP)

A read-only MCP server named `mssql` is connected to the `my_store` database. Use it to check the real schema or data instead of guessing from the entity classes:
- `list_tables`: lists all tables.
- `describe_table`: shows a table's columns, primary key and foreign keys.
- `read_data`: runs a single SELECT query and returns up to 200 rows.

It cannot modify the database. Make data or schema changes through the app or SQL Server directly.

The server's source is in `tools/MyStoreMcp` (a standalone project, not part of `MyStore.slnx`), and it's registered in `.mcp.json`. `.mcp.json` runs the built DLL, so after cloning or changing the server, build it:

```bash
dotnet build tools/MyStoreMcp -c Release
```

The connection string comes from the `MY_STORE_DB` environment variable. If it's not set, the server uses `Server=localhost;Database=my_store` with Windows auth. If the `mssql` tools are not available, the server probably hasn't been built yet.

## Testing

`MyStore.Tests` uses xUnit and Moq:

- **`UnitTests/`**: services (mocked repositories) and controllers (mocked services). Controllers use the real `AutoMapping` profile via `TestMapper.Create()`, not a mocked `IMapper`. No database needed.
- **`IntegrationTests/Repositories/`**: repositories against a real SQL Server test database.
- **`IntegrationTests/Api/`**: real HTTP requests to the API through `MyStoreApiFactory` (`WebApplicationFactory<Program>`), against the same test database. The factory removes logging providers, so NLog writes no files and sends no emails during tests.

The test database is `my_store_test` (connection string from the `MY_STORE_TEST_DB` environment variable, default `Server=localhost` with Windows auth). `DatabaseFixture` creates it from `MyStoreContext` with `EnsureCreated()`, seeds one category with two products, and deletes it at the end; the real `my_store` database is never touched. Every test class that uses it must have `[Collection(DatabaseCollection.Name)]`, and each test creates its own data (use `TestData.UniqueEmail()`), so tests don't depend on each other.

Existing files in `MyStore.Tests` must not be changed, deleted or moved; new tests go in new files. A `PreToolUse` hook (`.claude/hooks/protect-existing-tests.ps1`, registered in `.claude/settings.json`) enforces this.

## Architecture

Layered solution; each layer is its own project and references only the one below it:

```
MyStore (Web API: controllers, AutoMapper profile, wwwroot)
  -> Service (business logic, IXxxService)
    -> repository (EF Core data access, IXxxRepository, MyStoreContext)
      -> Entity (EF entity classes)
DTOs (request/response records) — referenced by MyStore only
```

- **Request flow:** Controller receives a DTO → maps it to an entity with AutoMapper (`MyStore/AutoMapping.cs`) → calls the service → service calls the repository → controller maps the returned entity back to a response DTO. Services and repositories work only with entities, never DTOs.
- **Layer responsibilities:** controllers only handle HTTP and DTO mapping, with no business logic; business logic goes in services; data access (`MyStoreContext`, EF queries) goes only in repositories, never in services or controllers.

### Dependency injection

All wiring is in `MyStore/Program.cs`; every layer depends on interfaces only, injected through constructors:

- Controllers receive `IXxxService`, `ILogger<T>` and `IMapper`.
- Services receive `IXxxRepository` (and `UserService` also receives `IPasswordService`).
- Repositories receive `MyStoreContext`.

Registrations:
- Every `IXxxRepository`/`XxxRepository` and `IXxxService`/`XxxService` pair, plus `IPasswordService`, is registered with `AddScoped`.
- `MyStoreContext` is registered with `AddDbContext` using `ServiceLifetime.Transient` and the `home` connection string.
- AutoMapper is registered with `AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies())`, which finds the `AutoMapping` profile.
- NLog is plugged in with `builder.Host.UseNLog()`.

### Other details

- **Entities and `MyStoreContext`** were generated by EF Core Power Tools (`repository/efpt.config.json`) from the existing database. Entities live in the `Entity` project (namespace `Entity`); the context is in namespace `repository.Entity`. Table/column mappings (snake_case DB names) are in `MyStoreContext.OnModelCreating`.
- **DTOs** are C# `record` types with positional, camelCase parameters (e.g. `UserDTOResponse(int userId, ...)`) and DataAnnotations for validation.
- **Password strength:** `UserService.CheckUserPassword` returns `false` when `PasswordService` scores the password below 2. `UsersController` calls it before adding or updating a user and returns `400 BadRequest` if it fails; no exception is thrown.
- **Logging:** NLog (`MyStore/nlog.config`) writes JSON logs to `c:\tmp\logger-<date>.json` and emails Error-level logs via SMTP.

