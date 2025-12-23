# Phase 4: Distributed Caching

**Timeline:** February 3 – February 9, 2026 (1 week)
**Intermediate Checkpoint:** February 6, 2026

## Goals
- Add Redis caching with cache-aside pattern.
- Implement cache invalidation driven by domain events.
- Measure performance improvements and hit rates.

## Execution Plan (suggested order)
1) Configure Redis connection, health check, and ICacheService abstraction.
2) Implement cache-aside for product by id with logging of hits/misses.
3) Expand to category lists, product lists, and carts with TTLs and prefixes.
4) Add domain-event-driven invalidation handlers.
5) Add cache stats endpoint and capture before/after timings for key reads.
6) Document cache key schema, TTL rationale, and stampede mitigation plan.

## Requirements (Intermediate Checkpoint)
1. **Redis Setup**
   - StackExchange.Redis configured via DependencyInjection.
   - appsettings connection string for Redis.

2. **Cache Service**
   - ICacheService: GetAsync<T>, SetAsync<T>, RemoveAsync, RemoveByPrefixAsync.
   - Implementation using Redis; JSON serialization.

3. **Cache-Aside (Initial)**
   - GetProductById uses cache key `product:{id}`, TTL 30m.
   - Logging for cache hits/misses.

## Requirements (Completion)
1. **Caching Coverage**
   - Products: by id, by category list.
   - Categories: all categories cached (2h TTL).
   - Shopping Cart: per customer cache (sliding 20m).
   - Config data: IMemoryCache for small lookups.

2. **Invalidation**
   - Handlers for ProductPriceChanged, ProductUpdated, OrderPlaced (cart invalidate).
   - Remove related keys and tagged groups.

3. **Cache Decorator (Optional Advanced)**
   - CachedProductRepository wrapping ProductRepository while keeping interface.

4. **Cache Warming**
   - Background service warms top products and categories on startup; scheduled refresh hourly.

5. **Metrics**
   - Cache hit/miss tracking; endpoint /api/cache/stats.
   - Performance comparison (cached vs uncached).

## Artifacts to Produce
- Cache key naming sheet (prefixes, TTLs, invalidation triggers).
- Metrics snapshot: hit rate, latency for cached vs uncached product fetch.
- Screenshot or log sample showing event-driven invalidation firing.
- Diagram of cache-aside flow with events.

## Acceptance Tests (behavioral)
- Cache miss on first GetProductById -> populates cache; second call is hit.
- Product price change event -> relevant product keys invalidated; subsequent fetch is miss then refreshed.
- Category list cache uses TTL and updates after invalidation.
- Cart cache uses sliding expiration; activity extends TTL.

## Risks to Watch
- Forgetting to invalidate related aggregates (product/category/cart coupling).
- Serialization issues (cycles, version drift); ensure DTOs for cache payloads.
- Cache stampede: consider locking/backoff on hot keys.
- Using shared Redis for unrelated workloads without prefixes.

## Tracking Checklist
- [ ] Redis connection + health check in place.
- [ ] Cache service hides serialization and key composition details.
- [ ] Cache-aside applied to identified endpoints with logging.
- [ ] Domain events trigger invalidation for products/orders/carts as planned.
- [ ] Metrics endpoint exposes hit/miss counts and latency deltas.

## Deliverables
- Redis wired with health check; ICacheService abstraction implemented with JSON payloads and key prefixing.
- Cache-aside applied to product by id, product lists, categories, and carts with documented TTLs.
- Domain-event-driven invalidation handlers clearing affected keys/prefixes (price change, product update, order placed/cart clear).
- Cache stats endpoint reporting hit/miss counts and latency deltas; logs include hit/miss markers.
- Performance measurements showing cached vs uncached timings and achieved hit rate (>80% target) captured in a brief report.

## Review Checklist
- Key naming consistency and collision avoidance.
- Invalidation correctness (all related keys cleared).
- TTL rationale documented.
- Serialization safe (no cycles); size reasonable.
- Cache stampede prevention (locking/backoff) considered.
- Choice of in-memory vs Redis justified per data type.
