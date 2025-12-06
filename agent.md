# PriceMon Agent Context

## Project Overview

PriceMon is a price monitoring and comparison platform tailored for Latvian online stores (1a.lv, dateks.lv, 220.lv) and Amazon.de. It tracks product prices over time to help users identify the best time to buy.

## Architecture

The solution follows a Clean Architecture approach with the following projects:

### 1. PriceMon.Core

- **Role**: Domain Layer.
- **Content**: Entities, Interfaces, Domain Logic.
- **Key Entities**:
  - `Product`: Represents an item being tracked.
  - `Store`: Represents a retailer (e.g., 1a.lv).
  - `PriceRecord`: A historical record of a product's price at a specific store and time.

### 2. PriceMon.Infrastructure

- **Role**: Infrastructure Layer.
- **Content**: Data Access implementation, External Service integrations.
- **Tech**: Entity Framework Core, MS SQL Server.
- **Context**: `ApplicationDbContext`.

### 3. PriceMon.Api

- **Role**: Presentation Layer (Backend).
- **Content**: RESTful API Controllers.
- **Tech**: ASP.NET Core Web API, Swagger.
- **Endpoints**:
  - `GET /api/products`: List all tracked products.
  - `POST /api/products`: Add a new product to track.

### 4. PriceMon.Web

- **Role**: Presentation Layer (Frontend).
- **Content**: User Interface.
- **Tech**: Blazor WebAssembly.
- **Pages**:
  - `Home.razor`: Displays the list of products.

### 5. PriceMon.Tests

- **Role**: Testing.
- **Content**: Unit tests for the solution.
- **Tech**: xUnit, EF Core InMemory.

## Development Environment

- **Docker**: Used for hosting the API (`pricemon-api`), Frontend (`pricemon-web`), and Database (`pricemon-db`) locally.
- **Database**: MS SQL Server running in a container.
- **Ports**:
  - API: `5000` (HTTP), `5001` (HTTPS)
  - Frontend: `8080`
  - Database: `1433`

## Current Status

- Basic project structure is set up.
- Database schema is defined and migrated.
- Basic CRUD API for Products is implemented.
- Simple Frontend to list products is implemented.
- Docker Compose orchestration is working.

## Next Steps

- Implement scraper logic for specific stores.
- Add background jobs for scheduled price checking.
- Enhance frontend with price history charts.
