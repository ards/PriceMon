# GitHub Copilot Instructions for PriceMon

## Tech Stack
- **Framework**: .NET 10
- **Backend**: ASP.NET Core Web API
- **Frontend**: Blazor WebAssembly
- **Database**: Microsoft SQL Server
- **ORM**: Entity Framework Core
- **Containerization**: Docker & Docker Compose
- **Testing**: xUnit, Playwright (planned)

## Coding Guidelines

### General
- Follow **Clean Architecture** principles.
- Use **Dependency Injection** for all services and repositories.
- Ensure all public APIs are documented with **Swagger/OpenAPI**.
- Prefer **Async/Await** patterns for I/O operations.

### Backend (PriceMon.Api & PriceMon.Infrastructure)
- Controllers should be thin; move business logic to `PriceMon.Core` or Services.
- Use **Entity Framework Core** for data access.
- Always use **Migrations** for database schema changes.
- Return `ActionResult<T>` from controller actions.
- Use `record` types for DTOs where appropriate.

### Frontend (PriceMon.Web)
- Use **Blazor WebAssembly**.
- Components should be small and reusable.
- Use `HttpClient` to communicate with the API.
- Manage state effectively, preferring parameters and event callbacks for parent-child communication.

### Testing
- Write **Unit Tests** for Core logic and Controllers.
- Use `InMemory` database for unit tests involving EF Core.
- Ensure tests are isolated and independent.

### Docker
- Ensure `Dockerfile`s are optimized (multi-stage builds).
- Use `docker-compose` for local development orchestration.
