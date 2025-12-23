# Phase 2: Domain Complexity & Domain Events

**Timeline:** January 6 – January 19, 2026 (2 weeks)
**Intermediate Checkpoint:** January 12, 2026

## Goals
- Introduce aggregates (Order as root), Inventory, Review, Payment.
- Add domain events (in-process) and handlers (logging/side-effects later).
- Implement Specification pattern with access control awareness.
- Complete order placement with inventory reservation in a transaction.

## Execution Plan (suggested order)
1) Add domain event primitives and dispatch hook in UnitOfWork/DbContext.
2) Model Order aggregate with state machine and OrderItem snapshot semantics.
3) Implement Inventory and its concurrency-safe Reserve/Release logic.
4) Add Specification abstractions + evaluator; retrofit Product/Order repositories to use it.
5) Wire transactional order placement handler (validation -> inventory reserve -> order submit -> events -> commit).
6) Add access-control aware specs and API endpoints for orders/inventory/reviews.
7) Expand tests: aggregates, specs, transactional flow with rollback and concurrency.

## Requirements (Intermediate Checkpoint)
1. **Domain Events Infrastructure**
   - IDomainEvent, IHasDomainEvents, IAggregateRoot.
   - BaseEntity holds DomainEvents collection; DomainEventDispatcher via MediatR.

2. **Entities**
   - Order (aggregate root) managing OrderItems; state machine Pending → Processing → Shipped → Delivered → Cancelled.
   - OrderItem with snapshot data (Name, SKU, UnitPrice) and totals.
   - Inventory with QuantityOnHand, QuantityReserved, QuantityAvailable (computed), ReorderLevel.
   - Review (ProductId, CustomerId, Rating, Comment, IsApproved, VerifiedPurchase).
   - Payment (OrderId, Method, Status, Amount, TransactionId).

3. **Domain Events (initial set)**
   - ProductCreatedEvent, ProductPriceChangedEvent.
   - OrderPlacedEvent, OrderStatusChangedEvent.
   - InventoryReservedEvent, InventoryReleasedEvent.

4. **Specification Pattern**
   - ISpecification<T> with Criteria, Includes, OrderBy, Paging, UserId, ApplyAccessControl.
   - BaseSpecification helpers; SpecificationEvaluator building IQueryable.

5. **Access Control**
   - OrdersByCustomerSpecification enforces current user can only access own orders.
   - AdminProductsSpecification allows viewing inactive/deleted.

## Requirements (Completion)
1. **Order Placement Flow**
   - Validate customer exists and active; products active; inventory available.
   - Reserve inventory per item (Inventory.Reserve) within UnitOfWork transaction.
   - Order.Submit() raises OrderPlacedEvent.
   - On failure, rollback transaction (inventory unchanged).

2. **Domain Event Handlers (in-process)**
   - Log OrderPlacedEvent; future use for cache invalidation/messaging.
   - Log InventoryReservedEvent; future use for warehouse notifications.

3. **Specifications Implemented**
   - ActiveProductsSpecification, ProductsByCategorySpecification, OrdersByCustomerSpecification, LowStockProductsSpecification.
   - Repositories ApplySpecification(spec) returning IQueryable for composition.

4. **APIs**
   - Orders: CreateOrder, GetOrderById, GetOrdersByCustomer, UpdateOrderStatus, CancelOrder.
   - Inventory: GetInventoryByProduct, RestockInventory.
   - Reviews: CreateReview, GetReviewsByProduct.

5. **Testing**
   - Integration: order creation reserves inventory; rollback on failure; concurrency conflict scenario.
   - Specification tests: includes applied, access control enforced, SQL shape (no N+1).

## Artifacts to Produce
- Sequence diagram of order placement showing inventory reservation and events.
- State diagram for Order transitions with allowed moves.
- Log snippets showing domain events dispatched.
- SQL profiler or EF log excerpt verifying single transaction for order placement.

## Acceptance Tests (key flows)
- Place order with sufficient inventory -> reserves quantities, OrderStatus = Pending/Submitted, events logged.
- Place order with missing product -> transaction rolled back; inventory unchanged.
- Cancel order before shipment -> inventory released; status updated; event emitted.
- Access control: customer cannot read another customer's orders; admin can.

## Risks to Watch
- State transitions that skip intermediate states; enforce via methods not setters.
- Inventory race conditions; ensure Version checks and retries if needed.
- Event dispatch timing: only after successful SaveChanges to avoid ghost events.
- Specifications leaking unwanted data (soft-deleted, inactive) when access control is ignored.

## Tracking Checklist
- [ ] Domain events stored on aggregates and cleared after dispatch.
- [ ] Order aggregate recalculates totals on every mutation.
- [ ] Inventory reserve/release guards against negative available.
- [ ] Specs include access control inputs (UserId/roles) where relevant.
- [ ] Integration tests cover rollback on failure and concurrency conflict.

## Deliverables
- Order aggregate enforcing state machine and totals; OrderItem snapshot fields persisted; illegal transitions blocked.
- Inventory entity with reserve/release methods using optimistic concurrency; availability never negative.
- Domain events emitted from aggregates and dispatched post-commit; handlers log and can be extended for side effects.
- Specification pattern implemented end-to-end (interfaces, evaluator, repository usage) including access-control aware specs.
- Transactional order placement flow: validates inputs, reserves inventory, creates order, dispatches events, rolls back on failure.
- APIs live for orders, inventory, and reviews with examples verified in Swagger/HTTP client.
- Tests: aggregate invariants, spec evaluator behavior, transactional reservation success/failure, concurrency conflict path.

## Review Checklist
- Aggregate consistency: Order modifies OrderItems internally; totals recalculated.
- State machine validity: illegal transitions prevented with clear errors.
- Inventory concurrency: Version token checked; conflicts handled.
- Domain events: raised at correct points; dispatched after SaveChanges.
- Specifications: composable, access control aware, tested.
- Transactions: UnitOfWork boundaries correct; no partial writes.
