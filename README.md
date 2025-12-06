# PriceMon

PriceMon is a price watcher and comparison platform designed to track prices from popular online stores in Latvia (1a.lv, dateks.lv, 220.lv) and Amazon.de. It stores item details and price history to help users make informed purchasing decisions.

## Tech Stack

- **Backend**: .NET 10 Web API
- **Frontend**: Blazor WebAssembly
- **Database**: Microsoft SQL Server
- **ORM**: Entity Framework Core
- **Containerization**: Docker & Docker Compose
- **Testing**: xUnit

## Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (for local development outside Docker)

## Getting Started

### Running with Docker (Recommended)

1. Clone the repository.
2. Navigate to the project root.
3. Run the following command to build and start the services:

    ```bash
    docker-compose up --build
    ```

4. The API will be available at `http://localhost:5000`.
5. The Frontend will be available at `http://localhost:8080`.
6. Swagger UI can be accessed at `http://localhost:5000/openapi/v1.json` (or configured UI path if enabled).

### Running Locally (Development)

1. Start the database using Docker:

    ```bash
    docker-compose up -d pricemon-db
    ```

2. Apply database migrations:

    ```bash
    dotnet ef database update --project PriceMon.Infrastructure --startup-project PriceMon.Api
    ```

3. Run the API:

    ```bash
    dotnet run --project PriceMon.Api
    ```

    The API will be available at the port specified in `launchSettings.json` (usually `http://localhost:5089` or `https://localhost:7172`).

## Project Structure

- **PriceMon.Api**: The ASP.NET Core Web API application.
- **PriceMon.Web**: The Blazor WebAssembly frontend application.
- **PriceMon.Core**: The domain layer containing entities and business logic.
- **PriceMon.Infrastructure**: The infrastructure layer with data access implementation.
- **PriceMon.Tests**: Unit and integration tests.

## Testing

Run the unit tests using the .NET CLI:

```bash
dotnet test
```
