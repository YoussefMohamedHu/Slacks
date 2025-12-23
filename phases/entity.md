# Entity Reference

Concise catalog of entities and key properties to speed development. Inherit from `BaseEntity` (Id, audit, soft-delete, Version) unless noted.

## Identity / Users
- **User (abstract)**: Id, Email, PasswordHash, PhoneNumber, IsActive, Roles (collection), CreatedAt, UpdatedAt.
- **Customer : User**: FirstName, LastName, DefaultAddress (Address VO), TotalSpent (Money), OrderCount, LoyaltyTier? (optional).
- **Admin : User**: Permissions (list/flags), DisplayName.

## Catalog
- **Product**: Id, Name, Description, Sku (base/parent SKU), BasePrice (Money), CategoryId, IsActive, Weight, Dimensions? (optional VO), Images (ProductImage VO list), OptionDefinitions (e.g., Color, Size), Variants (ProductVariant list).
- **ProductVariant**: Id, ProductId, Sku (variant), Price (Money, overrides base), QuantityOnHand, QuantityReserved, OptionSelections (collection of OptionName=Value pairs), Images (optional), IsActive.
- **Category**: Id, Name, Description, ParentCategoryId (nullable), IsActive, DisplayOrder, Slug.
- **Review**: Id, ProductId, CustomerId, Rating (1-5), Comment, IsApproved, VerifiedPurchase, CreatedAt.

## Inventory
- **Inventory** (if separated from variant): Id, ProductVariantId, QuantityOnHand, QuantityReserved, ReorderLevel, Location? (optional). If embedded, use ProductVariant quantities.

## Ordering
- **Order (aggregate root)**: Id, CustomerId, Status (Pending/Processing/Shipped/Delivered/Cancelled), OrderDate, PaymentStatus, Total (Money), Subtotal (Money), Shipping (Money), Tax (Money), Discount (Money), ShippingAddress (Address VO), BillingAddress (Address VO), OrderItems (list), Notes.
- **OrderItem**: Id, OrderId, ProductId, ProductVariantId, Name (snapshot), Sku (snapshot), Quantity, UnitPrice (snapshot Money), LineTotal (computed), OptionSelections (snapshot of variant options).
- **Payment**: Id, OrderId, Method, Status, Amount (Money), TransactionId, PaidAt, FailureReason.
- **Shipment (optional)**: Id, OrderId, Carrier, TrackingNumber, ShippedAt, DeliveredAt, Cost (Money).

## Caching & Messaging (Phase 4/5)
- **OutboxMessage**: Id (GUID), Type, Payload, OccurredOnUtc, ProcessedOnUtc?, AttemptCount, Error.
- **IntegrationMessage (idempotency store)**: MessageId, ProcessedOnUtc.
- **Saga/OrderProcessState**: CorrelationId, OrderId, CurrentStep, Status, Data blob, UpdatedAt.

## Analytics (computed/projection-only)
- DTO/projections only (not persisted): RevenueByCategory, TopProducts, CustomerLifetimeValue, etc.

## Value Objects (shared)
- **Money**: Amount, Currency.
- **Address**: Line1, Line2?, City, State, PostalCode, Country.
- **Email**: Value.
- **PhoneNumber**: Value.
- **ProductImage**: Url, AltText.
- **OptionSelection**: OptionName, Value (used in ProductVariant; snapshot in OrderItem).

## Rules & Notes
- ProductVariant inventory lives on the variant; avoid a single product-level quantity. Total available = sum of variant availability if needed.
- Uniqueness: SKU unique per variant; combination of OptionSelections unique per product.
- Soft delete applies to aggregates; filters must exclude IsDeleted by default.
- Concurrency: Version token on aggregates/entities; adjust repositories to handle retries as needed.
- Order totals computed from OrderItems; mutations recalc totals and enforce state rules.
- Domain events: ProductCreated/PriceChanged, OrderPlaced/StatusChanged, InventoryReserved/Released, etc.
