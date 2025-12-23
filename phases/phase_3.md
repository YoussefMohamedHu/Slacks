# Phase 3: LINQ Mastery & Query Optimization

**Timeline:** January 20 – February 2, 2026 (2 weeks)
**Intermediate Checkpoint:** January 26, 2026

## Goals
- Build complex analytics endpoints using advanced LINQ.
- Optimize EF Core queries (projections, AsNoTracking, AsSplitQuery, compiled queries).
- Introduce indexing strategy and performance measurement.

## Execution Plan (suggested order)
1) Define required analytics DTOs and shape queries to avoid over-fetching.
2) Implement initial 4 analytics queries, capture baseline timings and SQL logs.
3) Add query optimizations: projections, AsNoTracking, AsSplitQuery, compiled queries for hot paths.
4) Design and apply index migration; re-run timings.
5) Add remaining analytics endpoints and validate correctness with representative data.
6) Document before/after performance and any plan improvements.

## Requirements (Intermediate Checkpoint)
1. **Analytics Methods (initial 4)**
   - Revenue by category/time range.
   - Top products by revenue/quantity.
   - Top customers by spend.
   - Customer lifetime value.

2. **Query Optimizations**
   - AsNoTracking on read queries.
   - AsSplitQuery for multi-include queries.
   - Select projections directly to DTOs.
   - SQL logging enabled.

3. **Performance Baseline**
   - Capture execution times before optimizations.
   - Store sample outputs and logs.

## Artifacts to Produce
- Baseline vs optimized timings table for each query (include dataset size).
- SQL snippets or query plans for one representative query.
- Index rationale notes tied to specific query patterns.
- Sample API responses for analytics endpoints.

## Acceptance Tests (data correctness)
- Revenue by category over known seed data matches manual calculation.
- Top N queries return stable ordering and correct tie-breaking.
- Low stock alert returns only items below threshold; includes quantities.
- Compiled query path returns same results as non-compiled path.

## Risks to Watch
- N+1 via Include misuse; prefer projections.
- AsSplitQuery overuse causing extra round trips; balance vs cartesian explosion.
- Compiled queries with parameter shape drift; keep signatures stable.
- Index bloat or missing covering indexes for key filters/orderings.

## Tracking Checklist
- [ ] Baseline metrics captured before optimizations and stored in repo.
- [ ] All analytics endpoints use projections and AsNoTracking.
- [ ] Compiled queries limited to hot paths and tested.
- [ ] Index migration applied and documented.
- [ ] Integration tests validate aggregations and ordering.

## Requirements (Completion)
1. **Analytics Endpoints (8+)**
   - Revenue by category/time period.
   - Top N products by revenue.
   - Top N customers by spend.
   - Low stock alerts.
   - Customer lifetime value.
   - Average order value by month.
   - Product performance comparison (current vs previous period).
   - Customer cohort retention.
   - Trending products (week-over-week growth).

2. **Advanced LINQ Patterns**
   - GroupBy + Sum/Count, joins, SelectMany.
   - Window functions (RowNumber/Rank/DenseRank where EF supports).
   - Conditional aggregation and subqueries.

3. **Compiled Queries**
   - Hot paths compiled (e.g., GetProductById, GetOrdersByCustomer).

4. **Indexing**
   - Migration adding indexes: Product(CategoryId, SKU unique, IsActive), Order(CustomerId, OrderDate, Status), OrderItem(OrderId, ProductId), Customer(Email unique), composite (OrderDate, Status) and (CategoryId, IsActive).

5. **Performance Results**
   - 50%+ improvement on key queries after optimization.
   - Execution plan review (documented notes/screenshots).

## Deliverables
- 8+ analytics endpoints returning DTO projections (no over-fetch) with sample responses recorded.
- LINQ queries optimized with AsNoTracking/AsSplitQuery where appropriate and compiled queries on hot paths.
- Index migration authored, applied, and justified against query patterns; scripts checked in.
- Before/after performance table with dataset size, latency per endpoint, and observed plan improvements.
- Integration tests covering aggregations, ordering, paging, and parameter edge cases; compiled vs non-compiled parity verified.

## Review Checklist
- Correctness of aggregations and joins.
- N+1 avoided (projections, includes used judiciously).
- Projections before materialization; no over-fetching.
- AsSplitQuery used where needed to avoid cartesian explosion.
- Index choices justified; migration in repo.
- Compiled queries applied only to hot paths.
