# Phase 5: Message Queuing & Async Processing

**Timeline:** February 10 – February 23, 2026 (2 weeks)
**Intermediate Checkpoint:** February 16, 2026

## Goals
- Introduce RabbitMQ with MassTransit for async workflows.
- Implement outbox pattern for reliable messaging.
- Build saga for order processing with compensating actions.

## Execution Plan (suggested order)
1) Stand up RabbitMQ locally and wire MassTransit registration and health checks.
2) Define contracts (commands/events) and add consumers with retry policy.
3) Implement outbox table + worker to publish pending messages; add tracing/logging.
4) Model saga/process manager for order flow with compensations and persisted state.
5) Add idempotency layer (processed message store) and DLQ setup.
6) Add API endpoints/triggers that emit integration events; validate end-to-end flow.
7) Expand tests using MassTransit harness + integration tests for outbox/saga.

## Requirements (Intermediate Checkpoint)
1. **Messaging Setup**
   - MassTransit + RabbitMQ configured in DI.
   - Connection settings in appsettings.

2. **Message Contracts**
   - Commands: ProcessOrderCommand (point-to-point).
   - Events: OrderPlacedEvent (pub/sub integration event).

3. **Consumers**
   - SendOrderConfirmationEmailConsumer.
   - UpdateInventoryConsumer (denormalized stats).
   - UpdateAnalyticsConsumer.

4. **Retry Policy**
   - Polly-based or MassTransit retry: 3 attempts with exponential backoff.

## Requirements (Completion)
1. **Outbox Pattern**
   - OutboxMessage entity/table storing events in same transaction as aggregates.
   - Background worker publishes unprocessed messages, marks processed, handles retries.

2. **Saga / Process Manager**
   - Order processing saga: Submit → ProcessPayment → ReserveInventory → SendConfirmation → Complete.
   - Compensating actions: refund/cancel on failure.
   - Saga state persisted (e.g., OrderSagaState table).

3. **Idempotency & DLQ**
   - Track processed message IDs to avoid duplicates.
   - Dead Letter Queue for failed-after-retries; logging and manual replay path.

4. **Correlation & Tracing**
   - CorrelationId on messages; logging includes correlation for end-to-end trace.

5. **Testing**
   - In-memory MassTransit harness for consumer tests.
   - Integration tests: outbox saves + publishes; saga transitions; idempotent handler verification.

## Artifacts to Produce
- Topology diagram: exchanges/queues/bindings used by MassTransit.
- Outbox processing sequence (diagram or bullet timeline) with failure/retry path.
- Saga state diagram and persisted fields list.
- Log samples showing correlation IDs flowing through producers/consumers.

## Acceptance Tests (E2E)
- Order placed -> outbox saved -> worker publishes -> consumers run -> saga advances.
- Simulated consumer failure -> retries applied; after max retries message lands in DLQ.
- Duplicate message delivery -> idempotency store prevents duplicate side effects.
- Compensation: failure in ReserveInventory step triggers refund/cancel path.

## Risks to Watch
- Forgetting to mark outbox messages as processed leading to replays.
- Missing correlation IDs making tracing impossible.
- Saga transitions without guards causing inconsistent state.
- Inconsistent contract versions between producers and consumers.

## Tracking Checklist
- [ ] RabbitMQ connection healthy; MassTransit bus starts with retry policy.
- [ ] Outbox write occurs in same transaction as aggregates; worker publishes reliably.
- [ ] Saga state persisted and guarded; compensations implemented.
- [ ] Idempotency store keyed by message ID; DLQ configured and monitored.
- [ ] Harness/integration tests cover success, retry, and compensation flows.

## Deliverables
- RabbitMQ + MassTransit configured with health checks; commands/events deployed with exchange/queue topology documented.
- Outbox table/entity persisted in same transaction as aggregates; background worker publishes pending messages with retries and marks processed.
- Saga/process manager orchestrating order flow with persisted state and compensating actions for failed steps.
- Consumers implement idempotency (processed message store) and retry with backoff; DLQ configured and observable.
- Correlated logging/tracing showing message flow end-to-end (includes CorrelationId/ConversationId) with sample log excerpts.
- Tests: MassTransit harness for consumers, integration for outbox publish, saga happy path, retry and compensation scenarios.

## Review Checklist
- Clear separation: domain events (in-process) vs integration events (bus).
- Outbox stored within same transaction as aggregates.
- Idempotency safeguards (processed message store).
- Retry and DLQ policies properly configured.
- Saga state machine correctness and compensation paths.
- Message payloads include required context (ids, amounts, timestamps).
