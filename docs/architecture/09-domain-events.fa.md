# ۰۹ — Domain Events

## مفهوم چیست؟

Domain Event بیان می‌کند **چیزی در Domain رخ داده که برای همان Bounded Context معنادار است** — مثلاً «سفارش ثبت شد» یا «موجودی رزرو شد».

## چرا لازم است؟

جدا کردن side-effectهای داخل ماژول از Aggregate، بدون آلوده‌کردن Aggregate به Infrastructure.

## چه مشکلی را حل می‌کند؟

متدهای غول‌پیکر Aggregate که هم Invariant را اعمال می‌کنند هم ایمیل می‌فرستند هم جدول Read model را آپدیت می‌کنند.

## چگونه در ModuShop پیاده شده؟

1. Aggregate از `AggregateRoot` ارث می‌برد و `RaiseDomainEvent` می‌کند.
2. در `ModuleDbContextBase.SaveChangesAsync`:
   - Domain Events جمع‌آوری و Clear می‌شوند؛
   - `SaveChanges` دیتابیس انجام می‌شود؛
   - سپس با MediatR `IPublisher` منتشر می‌شوند.

نمونه‌ها:
- `OrderPlacedDomainEvent`, `OrderPaidDomainEvent`, `OrderCancelledDomainEvent`
- `StockReservedDomainEvent`, `StockReleasedDomainEvent`, `StockCommittedDomainEvent`
- `PaymentInitiatedDomainEvent`, `PaymentSucceededDomainEvent`, `PaymentFailedDomainEvent`

```mermaid
sequenceDiagram
  participant A as CustomerOrder
  participant DB as OrderDbContext
  participant P as MediatR Publisher
  participant H as Domain Event Handler
  A->>A: RaiseDomainEvent(OrderPlaced)
  A->>DB: SaveChangesAsync
  DB->>DB: Persist aggregate
  DB->>P: Publish events
  P->>H: Handle in-process
```

**مهم:** Domain Event قرارداد بین‌ماژولی نیست. برای Crossing boundary از Integration Event استفاده کنید.

## فایل‌های پیاده‌سازی

- `AggregateRoot.cs`, `IDomainEvent.cs`
- `ModuleDbContextBase.SaveChangesAsync`
- `Order.Domain/Events/OrderDomainEvents.cs`
- `Inventory.Domain/Events/InventoryDomainEvents.cs`
- `Payment.Domain/Events/PaymentDomainEvents.cs`

## جایگزین‌ها

- بازگرداندن Event از متد و Publish دستی در Application (قابل قبول؛ اینجا داخل DbContext متمرکز شده)
- فقط Integration Event حتی برای داخل ماژول (سنگین و مبهم)

## Trade-offها

Publish بعد از Commit یعنی Handler Domain Event دیگر در همان DB Transaction نیست. اگر Handler باید اتمیک با Aggregate باشد، بهتر است کار در همان Aggregate/Application قبل از Save انجام شود یا به Outbox Integration Event تبدیل شود.

## اشتباهات رایج

- Handler Domain Event که ماژول دیگر را با DbContext صدا می‌زند.
- فرض Exactly-once برای Domain Event پس از Commit (در Crash بین Commit و Publish ممکن است از دست برود — به همین دلیل Integrationهای حیاتی Outbox دارند).
- Event بدون نام پایدار و داده‌های ناکافی.

## تفاوت با Microservices

Domain Event معمولاً از مرز سرویس خارج نمی‌شود. چیزی که از مرز رد می‌شود Integration Event نسخه‌بندی‌شده است.
