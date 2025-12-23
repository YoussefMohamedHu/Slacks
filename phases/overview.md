# Slacks E-Commerce - Learning Phases Overview

## 9-Week Learning Journey

This document describes the 9-week roadmap for building Slacks, a production-grade e-commerce system using .NET 8, Clean Architecture, and DDD.

---

## Timeline Summary

| Phase | Duration | Focus Area | Key Deliverable |
|-------|----------|------------|-----------------|
| [Phase 1](phase_1.md) | Week 1 | Foundation with DDD & Value Objects | Product, Category, Customer CRUD API |
| [Phase 2](phase_2.md) | Weeks 2-3 | Domain Complexity & Events | Order placement with inventory reservation |
| [Phase 3](phase_3.md) | Weeks 4-5 | LINQ Mastery & Performance | Analytics dashboard with optimized queries |
| [Phase 4](phase_4.md) | Week 6 | Distributed Caching | Cached catalog with >80% hit rate |
| [Phase 5](phase_5.md) | Weeks 7-8 | Message Queuing & Async | Async order pipeline with outbox |
| [Phase 6](phase_6.md) | Week 9 | Parallelism & Performance | Bulk ops, concurrency, benchmarks |

**Total Duration**: 9 weeks (strict timeline starting December 30, 2025)

---

## How to Use This Roadmap

1) Create a branch per phase (`phase-{N}-checkpoint`, `phase-{N}-complete`).
2) Start from the goals, then work down the requirements sections in order.
3) At each checkpoint, gather evidence (tests, screenshots, logs) and attach to the PR.
4) Do a short retrospective at the end of each phase; capture learnings in the phase file.

---

## Evidence to Collect Per Phase

- Tests: counts, pass/fail, coverage snapshot.
- Migrations: generated scripts, applied status.
- API proof: screenshots of Swagger/HTTP results for key endpoints.
- Performance: before/after timings for hot paths.
- Observability: logs showing expected domain events or message flows (later phases).

---

## Technology Stack (Reference)

### Core
- .NET 8, C# 12, ASP.NET Core Web API

### Data Access
- Entity Framework Core 8.0.11, SQL Server (LocalDB)

### Patterns & Libraries
- MediatR 12.4.1, FluentValidation 11.9.2, AutoMapper 13.0.1, Bogus 35.6.1
- Later: StackExchange.Redis 2.8.16, MassTransit 8.3.3, Polly 8.4.2, BenchmarkDotNet 0.14.0

---

## Success Criteria

### Code Quality
- No compiler warnings; analyzers clean
- All tests passing (100+ by end)
- Code coverage > 80% for domain + application
- Clean Architecture boundaries respected; DDD tactical patterns in place

### Performance Targets
- Product list API < 100ms cached, < 500ms uncached
- Order placement < 1s including inventory reservation
- Analytics queries < 2s
- Cache hit rate > 80%
- Bulk import: 10,000 products < 30s

### Functional Coverage
- 30+ API endpoints across aggregates
- Inventory-aware order flow with rollback
- 8+ analytics reports (Phase 3)
- Redis caching with invalidation (Phase 4)
- Async order processing via queue (Phase 5)
- Parallel bulk operations with conflict handling (Phase 6)

---

## Review Process

### Intermediate Checkpoint (per phase)
- Branch: `phase-{N}-checkpoint`
- Draft PR labeled WIP with evidence (tests, screenshots, logs)
- Reviewer focuses on direction and architectural risks (30-45 min)

### Phase Completion
- Branch: `phase-{N}-complete`
- Full PR with changelog, migrations summary, perf notes
- All tests green; reviewer deep-dive (1-2 hours)
- Approval required before starting next phase

### Review Criteria
1. Architecture: boundaries, dependencies, abstractions
2. Domain Model: invariants, encapsulation, aggregate consistency
3. Performance: query shape, caching, concurrency
4. Testing: coverage, meaningful assertions, integration points
5. Code Quality: readability, SOLID, error handling
6. Documentation: READMEs, API examples, changelog entries

---

## Learning Outcomes

Architecture & Design
1. Clean Architecture with disciplined dependencies
2. DDD tactical patterns (entities, value objects, aggregates, domain events)
3. CQRS with MediatR
4. Repository + Unit of Work without generic base
5. Specification pattern for complex queries
6. Result pattern for rich errors

Data & Performance
7. Advanced LINQ (grouping, joins, windowing)
8. EF Core optimization (compiled queries, indexes, query splitting)
9. Indexing strategy and query plan review
10. Performance profiling and measurement

Distributed Systems
11. Redis caching and invalidation strategies
12. Messaging with RabbitMQ and MassTransit
13. Saga/process manager basics and compensations
14. Outbox for reliable messaging

Concurrency & Parallelism
15. Optimistic concurrency control
16. Parallelism (Task, PLINQ) with DbContext safety
17. Performance testing with BenchmarkDotNet

---

## Definition of Done by Phase (High Level)

- Phase 1: CRUD for product/category/customer, migrations applied, 30+ tests.
- Phase 2: Order aggregate with inventory reservation, domain events dispatched, rollback paths covered.
- Phase 3: 8+ analytics endpoints, compiled queries, indexes migration, perf deltas recorded.
- Phase 4: Redis cache-aside with invalidation, cache hit metrics, cache stats endpoint.
- Phase 5: MassTransit + RabbitMQ, outbox worker, saga for order processing, idempotent consumers.
- Phase 6: Bulk import and concurrent orders with retries, PLINQ workloads, BenchmarkDotNet reports.

---

## Next Steps After Phase 6

Optional Advanced Topics
- AuthZ/AuthN (JWT, Identity), API versioning, rate limiting
- Distributed tracing (OpenTelemetry), structured logging (Serilog)
- Health checks, Dockerization, CI/CD
- Event sourcing, CQRS read models, GraphQL

Production Readiness
- Security review, load testing, alerting/monitoring
- Backup and disaster recovery

---

## Phase Details

- [Phase 1: Foundation with DDD & Value Objects](phase_1.md)
- [Phase 2: Domain Complexity & Domain Events](phase_2.md)
- [Phase 3: LINQ Mastery & Query Optimization](phase_3.md)
- [Phase 4: Distributed Caching](phase_4.md)
- [Phase 5: Message Queuing & Async Processing](phase_5.md)
- [Phase 6: Parallelism & Performance](phase_6.md)

---

*Start Date: December 30, 2025*  
*Completion Target: March 2, 2026*
