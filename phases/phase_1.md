# Phase 1: Foundation with DDD & Value Objects

**Timeline:** December 30, 2025 – January 5, 2026 (1 week)
**Intermediate Checkpoint:** January 2, 2026

## Goals
- Establish Clean Architecture skeleton.
- Implement DDD building blocks: value objects, entities with domain validation, soft delete, audit, and concurrency.
- Deliver Product/Category/Customer CRUD with Result pattern and global error handling.

## Execution Plan (suggested order)
1) Finish common primitives (Result, BaseEntity, value objects) and wire EF conventions.
2) Model Product, Category, Customer with factories/methods that enforce invariants.
3) Add DbContext + configurations (owned types, indexes, concurrency, soft-delete filter).
4) Implement repositories + IUnitOfWork; hook audit fields via ICurrentUserService.
5) Add commands/queries + validators + mappings; expose CRUD endpoints.
6) Add middleware (exception handling), connection string, and initial migration; seed dev data.
7) Write tests: domain rules -> handlers -> integration (CRUD, soft delete, concurrency token).

## Requirements (Intermediate Checkpoint)
1. **Value Objects**
   - Money (Amount, Currency) with arithmetic.
   - Address (Street, City, State, ZipCode, Country) as owned type.
   - Email (format + max length), PhoneNumber (normalized digits).
   - ProductImage collection (Url, AltText, DisplayOrder) as owned collection.

2. **Base Infrastructure**
   - BaseEntity: Id, CreatedAt, CreatedBy, UpdatedAt, UpdatedBy, IsDeleted, DeletedAt, Version (concurrency token).
   - IAggregateRoot marker, Result/Result<T> for success/failure.

3. **Domain Entities (initial scope)**
   - Product: factory (Create), methods (UpdatePrice, UpdateStock, DeductStock, UpdateDetails), images collection, business validation.
   - Category: self-referencing hierarchy (ParentCategoryId), IsActive, DisplayOrder.
   - Customer: Email, PhoneNumber, TotalSpent (Money), OrderCount, IsActive.

4. **Persistence & Repositories**
   - IUnitOfWork with Products, Categories, Customers.
   - Specific repos (no generic base) returning IQueryable for specs.
   - SlacksDbContext: DbSets, soft delete query filter, audit in SaveChangesAsync, Version as concurrency token.
   - EF configs: owned types (OwnsOne/OwnsMany), max lengths, precision, unique indexes (Email, SKU), concurrency token.

5. **Application Layer**
   - DependencyInjection: MediatR, FluentValidation, AutoMapper.
   - ICurrentUserService (header X-User-Id or route value), registered in Infrastructure.
   - AutoMapper profile for Product/Category/Customer DTOs.

6. **Web API Layer**
   - Program.cs uses AddApplication()/AddInfrastructure().
   - GlobalExceptionHandlingMiddleware returning ProblemDetails; logs errors.
   - appsettings.Development.json with LocalDB connection string.

## Requirements (Completion)
1. **CRUD Endpoints**
   - Products: Create, Update, Delete (soft), GetById, GetAll, GetPaged.
   - Categories: Create, Update, Delete, GetById, GetAll.
   - Customers: Create, Update, GetById.

2. **Command/Query Handlers**
   - Commands validate trivial input via FluentValidation; delegate business rules to domain factories/methods.
   - Cross-check SKU uniqueness in handler before Product.Create.

3. **Validation Layers**
   - FluentValidation: required, lengths, formats.
   - Domain: business invariants (price > 0, cost <= price, stock >= 0, weight > 0).

4. **Error Handling**
   - Result<T> mapped to ActionResult; validation -> 400, not found -> 404, domain failures -> 400, unhandled -> 500 with ProblemDetails.

5. **Testing**
   - Domain unit tests: value objects, Product.Create, UpdatePrice rules.
   - Application unit tests: handler with mocked IUnitOfWork.
   - Integration tests (LocalDB): repository CRUD, soft delete, concurrency conflicts.

6. **Seed Data (Dev)**
   - Bogus-based seeding: 50 categories (hierarchy), 500 products (with images), 100 customers.
   - Seed runs only in Development after migrations.

## Artifacts to Produce
- ERD (simple diagram) showing Product, Category, Customer, owned types, relationships.
- Migration script snapshot and applied status.
- Swagger screenshot proving CRUD endpoints.
- Test results summary (counts per project) and coverage snapshot.

## Acceptance Tests (happy paths)
- Create product with valid SKU -> 201, returns id; GetById returns price and images.
- Update price below zero -> 400 with domain error; SKU duplicate -> 400.
- Soft delete product -> IsDeleted true; filtered out from GetAll unless explicitly requested.
- Concurrency: two updates on same product -> second fails with 409 or domain error mapped.

## Risks to Watch
- Forgetting query filter for soft delete leading to polluted reads.
- Sharing DbContext across requests; ensure scoped lifetime only.
- Value object immutability: do not expose setters; use factories.
- Validation layering: domain invariants must stay in entities, not only in FluentValidation.

## Tracking Checklist
- [ ] DbContext configured with soft-delete filter and concurrency token.
- [ ] Owned types mapped with proper precision/lengths.
- [ ] All commands/queries validated and return Result mapped to ProblemDetails.
- [ ] Seed data guarded by environment check and idempotent.
- [ ] Integration tests prove CRUD + soft delete + concurrency behavior.

## Deliverables
- CRUD surface (10+) for Product/Category/Customer exposed in Swagger with sample requests/responses captured.
- Result pattern mapped to HTTP via middleware/filters; consistent ProblemDetails payloads for validation, domain, not-found, and unhandled errors.
- Global exception handling middleware enabled and logging errors with correlation/request id.
- EF core model complete: DbSets, owned type mappings, concurrency token, soft-delete filter; initial migration generated and applied to LocalDB with script snapshot.
- Seed data (dev-only) inserts hierarchies, products with images, customers; idempotent and guarded by environment check.
- Tests: 30+ unit (domain + application) and 10+ integration (repository CRUD, soft delete, concurrency) all passing with coverage snapshot.

## Review Checklist
- Encapsulation: private setters, factory methods, domain methods enforce invariants.
- Value objects: immutable, equality implemented, validated.
- EF mappings: owned types configured, precision/lengths, indexes, concurrency token.
- Soft delete: query filter, delete toggles IsDeleted, restore logic available.
- Validation layering: trivial vs business rules separated.
- Tests: cover domain rules and repository behavior.
