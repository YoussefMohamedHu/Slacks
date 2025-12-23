# Project Structure & Deliverables Map

A high-level structure of the solution with where key deliverables land. Use this as a checklist when implementing each phase.

```
Slacks.sln
├─ src/
│  ├─ Slacks.Domain/
│  │  ├─ Common/            # BaseEntity, Result, IAggregateRoot, domain events infra
│  │  ├─ Enums/             # Currency, etc.
│  │  ├─ ValueObjects/      # Money, Address, Email, PhoneNumber, ProductImage
│  │  ├─ Entities/          # Product, Category, Customer, Inventory, Order, OrderItem, Review, Payment
│  │  ├─ Specifications/    # ISpecification, evaluator, concrete specs (active products, orders by customer, etc.)
│  │  └─ Events/            # Domain events (ProductCreated, OrderPlaced, InventoryReserved, etc.)
│  │
│  ├─ Slacks.Application/
│  │  ├─ Abstractions/      # IUnitOfWork, repositories, ICurrentUserService, caching, messaging ports
│  │  ├─ Behaviors/         # MediatR behaviors (logging, validation)
│  │  ├─ Products/          # Commands/queries, validators, DTOs, profiles
│  │  ├─ Categories/        # Commands/queries, validators, DTOs, profiles
│  │  ├─ Customers/         # Commands/queries, validators, DTOs, profiles
│  │  ├─ Orders/            # Commands/queries (place, update status), validators, DTOs, profiles
│  │  ├─ Inventory/         # Queries/commands for reserve/restock
│  │  ├─ Reviews/           # Commands/queries
│  │  ├─ Analytics/         # LINQ-heavy queries and compiled query definitions
│  │  ├─ Caching/           # Cache keys, policies, decorators (Phase 4)
│  │  ├─ Messaging/         # Integration events/contracts (Phase 5)
│  │  └─ DI/                # AddApplication extension
│  │
│  ├─ Slacks.Infrastructure/
│  │  ├─ Persistence/
│  │  │  ├─ SlacksDbContext.cs
│  │  │  ├─ Configurations/ # EF configurations for aggregates and owned types
│  │  │  ├─ Interceptors/   # Audit, soft delete, concurrency helpers
│  │  │  └─ Migrations/     # EF Core migrations per phase
│  │  ├─ Repositories/      # ProductRepository, OrderRepository, etc. implementing interfaces
│  │  ├─ Services/          # CurrentUserService, CacheService (Redis), OutboxPublisher
│  │  ├─ Messaging/         # MassTransit setup, consumers, saga state (Phase 5)
│  │  ├─ Outbox/            # Outbox entities, worker, schedulers (Phase 5)
│  │  ├─ Caching/           # Redis connection, cache decorator (Phase 4)
│  │  └─ DI/                # AddInfrastructure extension, health checks
│  │
│  ├─ Slacks.WebApi/
│  │  ├─ Controllers/       # Products, Categories, Customers, Orders, Inventory, Reviews, Analytics
│  │  ├─ Middleware/        # GlobalExceptionHandlingMiddleware
│  │  ├─ Filters/           # Result/ProblemDetails mapping if used
│  │  ├─ Contracts/         # Request/response models exposed via API
│  │  ├─ Config/            # Swagger, versioning (future), caching/messaging wiring
│  │  └─ Program.cs         # Calls AddApplication/AddInfrastructure, middleware pipeline
│  │
│  └─ Slacks.Seeding/ (optional) # Dev-only seeding helpers
|
├─ tests/
│  ├─ Slacks.Domain.UnitTests/
│  │  ├─ ValueObjects/      # Money, Address, Email, PhoneNumber, ProductImage tests
│  │  ├─ Entities/          # Product, Category, Order, Inventory invariants and behaviors
│  │  └─ Events/            # Domain events triggering correctness
│  │
│  ├─ Slacks.Application.UnitTests/
│  │  ├─ Handlers/          # Command/query handlers with mocked repos/UoW
│  │  ├─ Validators/        # FluentValidation tests
│  │  └─ Behaviors/         # Pipeline behaviors
│  │
│  └─ Slacks.Infrastructure.IntegrationTests/
│     ├─ Repositories/      # CRUD, soft delete, concurrency, specs
│     ├─ DbContext/         # Filters, owned types, migrations application
│     ├─ Caching/           # Redis cache-aside hit/miss (Phase 4)
│     ├─ Messaging/         # Outbox publishing, consumer flows (Phase 5)
│     └─ Parallelism/       # Concurrent order scenarios, bulk import (Phase 6)
|
├─ phases/
│  ├─ overview.md           # 9-week plan and success criteria
│  ├─ phase_1.md .. phase_6.md # Phase goals, requirements, deliverables
│  └─ structure.md          # This file
|
├─ docs/ (optional)
│  ├─ erd.png / erd.md      # ERD for aggregates and owned types
│  ├─ sequences/            # Sequence diagrams (order placement, cache-aside, messaging)
│  └─ benchmarks/           # BenchmarkDotNet reports and perf tables
|
└─ README.md                # Root overview, build/run instructions
```
