# Phase 6: Parallelism & Performance

**Timeline:** February 24 – March 2, 2026 (1 week)
**Intermediate Checkpoint:** February 27, 2026

## Goals
- Apply parallelism safely with EF Core (DbContext per scope).
- Implement bulk operations and stress tests.
- Add performance benchmarks with BenchmarkDotNet.

## Execution Plan (suggested order)
1) Identify candidate workloads for parallelism (dashboard queries, imports, calculations).
2) Ensure DI provides DbContext per scope; add guardrails/doc for thread safety.
3) Implement dashboard parallel queries with cancellation support.
4) Build bulk import pipeline (batching, streaming read, parallel parse) and measure variants.
5) Add concurrent order simulation with retry strategy; capture conflict metrics.
6) Add PLINQ calculation workload and BenchmarkDotNet projects/benchmarks.
7) Run stress tests; summarize throughput/latency and optimal DOP findings.

## Requirements (Intermediate Checkpoint)
1. **Parallel Queries**
   - Dashboard uses Task.WhenAll for independent queries (products, orders, customers, inventory stats), each with its own DbContext scope.

2. **Parallel Calculations**
   - Parallel price calculation over 1000+ products (Parallel.ForEach or PLINQ).

3. **Cancellation**
   - CancellationToken propagated through parallel operations.

## Requirements (Completion)
1. **Bulk Import**
   - Import 10k+ products from CSV/JSON using batch AddRangeAsync (e.g., 1000 per batch) with parallel parsing.
   - Compare sequential vs batched vs parallel approaches.

2. **Concurrent Order Processing**
   - Simulate 100 concurrent order placements; ensure no overselling.
   - Handle DbUpdateConcurrencyException with retry (max 3 attempts).

3. **PLINQ & Data Parallelism**
   - Shipping cost calculation for 10k orders using PLINQ; measure speedup.

4. **Degree of Parallelism (DOP) Tuning**
   - Test DOP values (2, 4, 8, CPU count); document optimal per workload.

5. **Exception Handling**
   - AggregateException handling for parallel tasks; structured logging.

6. **Benchmarks**
   - BenchmarkDotNet: sequential vs parallel import; cached vs uncached fetch; compiled vs regular query.

7. **Stress Testing**
   - Metrics: throughput, p50/p95/p99 latency, error rate.
   - Cache invalidation under load.

## Artifacts to Produce
- Dashboard timing table comparing sequential vs Task.WhenAll.
- Bulk import benchmark results (sequential vs batched vs parallel) with dataset size noted.
- Concurrency test report: attempts, conflicts encountered, retries, final success rate.
- BenchmarkDotNet output artifacts committed (summary markdown/CSV).

## Acceptance Tests (performance and safety)
- Dashboard endpoints complete within target when run in parallel and respect cancellation.
- Bulk import of 10k products finishes within 30s in optimized path; data counts match input.
- Concurrent order simulation shows no overselling; conflicts handled via retries up to limit.
- PLINQ shipping cost calculation yields same totals as sequential version.

## Risks to Watch
- Sharing DbContext across tasks; enforce scoped factory usage only.
- Over-parallelization causing thread pool starvation; tune DOP.
- Silent swallowed exceptions inside parallel loops; ensure aggregated logging.
- Benchmarking in Debug mode; ensure Release + no debugger for trustworthy results.

## Tracking Checklist
- [ ] DbContext factory or scope-per-task pattern implemented.
- [ ] Parallel flows propagate CancellationToken.
- [ ] Bulk import validates inputs and handles partial failures with rollback or resume logic.
- [ ] Concurrency retries capped and logged; metrics collected.
- [ ] BenchmarkDotNet baselines recorded and committed.

## Deliverables
- Bulk import endpoint/tool handling 10k+ products with batching and parallel parse; runbook with timings for sequential vs batched vs parallel.
- Concurrent order processing simulation (>=100 parallel attempts) with retry-on-concurrency; metrics captured (conflicts, retries, success rate).
- PLINQ-based calculation workload (e.g., shipping costs) demonstrating correctness vs sequential and recorded speedup.
- BenchmarkDotNet reports checked in (artifacts/summary) comparing key workloads (import variants, cached vs uncached fetch, compiled vs non-compiled query).
- Stress test summary with throughput and p50/p95/p99 latency plus recommended degree of parallelism and any safeguards applied.

## Review Checklist
- DbContext never shared across threads; scope-per-task enforced.
- Cancellation respected in long operations.
- Concurrency conflicts retried safely; no lost updates.
- Parallel overhead justified by measured gains.
- Benchmarks reproducible and documented.
- Error handling in parallel paths aggregated and logged.
