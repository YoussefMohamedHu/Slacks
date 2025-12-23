# Slacks E-Commerce Platform

Enterprise-ready e-commerce backend built on .NET 8 with Clean Architecture, DDD, CQRS, and production concerns including caching, messaging, and observability.

---

## At a Glance
- Rich catalog with product variants (size/color), per-variant pricing, and inventory.
- Customer accounts, orders, payments, and moderated reviews.
- Inventory reservation with optimistic concurrency and rollback safety.
- Query-optimized analytics endpoints for revenue, top products/customers, low stock, cohorts.
- Redis cache-aside for hot reads; RabbitMQ/MassTransit for async workflows with outbox reliability.
- Automated seeding (development), migrations, and comprehensive automated tests (unit + integration).

---

## Architecture
- **Domain**: Entities, value objects, domain events; no external dependencies.
- **Application**: Commands/queries (MediatR), validation (FluentValidation), mapping (AutoMapper), orchestration.
- **Infrastructure**: EF Core (SQL Server), repositories, caching (Redis), messaging (MassTransit/RabbitMQ), outbox, background services.
- **WebApi**: REST controllers, middleware (global exception handling), Swagger/OpenAPI exposure.

Key patterns: Repository (per aggregate), Specification, Unit of Work, Result, CQRS, cache-aside, outbox, saga/process manager for orders.

---

## Core Capabilities
- **Catalog**: Products with variants, pricing overrides, images, categories, and review moderation.
- **Inventory**: Per-variant quantities with reserve/release, low-stock alerts.
- **Orders**: State machine (Pending -> Processing -> Shipped -> Delivered/Cancelled), totals, shipping/billing addresses, payments.
- **Analytics**: Revenue, top products/customers, low stock, cohorts; compiled queries and indexes for performance.
- **Caching**: Redis-backed cache-aside for products, categories, carts with event-driven invalidation.
- **Messaging**: RabbitMQ + MassTransit with outbox for reliable delivery and idempotent consumers; saga for order processing.

---

## Technology Stack
- .NET 8, C# 12
- SQL Server (LocalDB for dev), EF Core 8
- MediatR, FluentValidation, AutoMapper
- Redis (StackExchange.Redis)
- RabbitMQ (MassTransit), Polly for resilience
- xUnit, Moq, FluentAssertions, EFCore.InMemory, BenchmarkDotNet
- Swagger/OpenAPI, Bogus for seed data

---

## Getting Started
### Prerequisites
- .NET 8 SDK
- SQL Server LocalDB (or SQL Server instance)
- Redis (for caching scenarios)
- RabbitMQ (for messaging scenarios)

### Setup
1) Restore packages:
```
dotnet restore
```
2) Configure connection strings in src/Slacks.WebApi/appsettings.Development.json:
```
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=SlacksDb;Trusted_Connection=true;MultipleActiveResultSets=true"
}
```
3) Apply migrations:
```
cd src/Slacks.WebApi
dotnet ef database update --project ../Slacks.Infrastructure
```
4) Run the API:
```
dotnet run
```
5) Open API docs: https://localhost:5001/swagger

---

## Configuration
- Database: ConnectionStrings:DefaultConnection
- Redis: Redis:ConnectionString
- RabbitMQ: RabbitMq:Host, Username, Password
- Logging: Serilog or default ASP.NET Core logging
- Seeding: Development-only seed toggles under Seeding

---

## Running Tests
- All tests: dotnet test
- Domain/Application unit tests: isolated
- Infrastructure integration tests: LocalDB/EFCore.InMemory

---

## Operations
- Migrations: dotnet ef migrations add <Name> --project src/Slacks.Infrastructure --startup-project src/Slacks.WebApi
- Health: add ASP.NET Core health checks for DB/Redis/RabbitMQ.
- Observability: structured logs; extend with OpenTelemetry for traces/metrics.

---

## Security & Reliability
- Optimistic concurrency tokens to prevent lost updates.
- Soft delete with global query filters where applicable.
- Validation at API boundary and domain invariants within entities.
- Outbox + idempotent consumers for reliable delivery.
- Cache invalidation via domain/integration events to avoid stale reads.

---

## Performance Targets
- Product list: < 100ms cached, < 500ms uncached (p95)
- Order placement: < 1s including inventory reservation (p95)
- Analytics queries: < 2s (p95)
- Cache hit rate: > 80%
- Bulk import (10k products): < 30s

---

## Project Structure
```
src/
  Slacks.Domain/          # Entities, value objects, events, specs
  Slacks.Application/     # Commands, queries, validators, mappings
  Slacks.Infrastructure/  # EF Core, repositories, caching, messaging, outbox
  Slacks.WebApi/          # Controllers, middleware, DI wiring

tests/
  Slacks.Domain.UnitTests/
  Slacks.Application.UnitTests/
  Slacks.Infrastructure.IntegrationTests/
```

---

## License
MIT License. See LICENSE for details.

---

*Last Updated: December 23, 2025*
