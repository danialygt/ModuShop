# ۱۰ — Integration Events

## مفهوم چیست؟

Integration Event قرارداد **بین ماژول‌ها** (و در آینده بین سرویس‌ها) است: پایدار، نسخه‌بندی‌شده، و حمل‌کنندهٔ دادهٔ لازم برای واکنش ماژول دیگر.

## چرا لازم است؟

پس از موفقیت پرداخت، Order باید Confirm شود و Inventory باید Commit شود — بدون اینکه Payment به Domain آن‌ها وابسته باشد.

## چه مشکلی را حل می‌کند؟

Dual write ناامن (Commit DB + Publish مستقیم) و coupling ساختاری بین ماژول‌ها.

## چگونه در ModuShop پیاده شده؟

Base:
- `IIntegrationEvent`, `IntegrationEventBase` (EventId, OccurredOnUtc, Version, EventType)

رویدادهای تجارت در `CommerceIntegrationEvents.cs`:
| EventType | Record |
| --- | --- |
| `order.placed` | `OrderPlacedIntegrationEvent` |
| `payment.succeeded` | `PaymentSucceededIntegrationEvent` |
| `payment.failed` | `PaymentFailedIntegrationEvent` |
| `inventory.reserved` / `inventory.released` | Inventory* |
| `catalog.product_published` | `ProductPublishedIntegrationEvent` |
| `returning.approved` | `ReturnApprovedIntegrationEvent` |
| `notification.requested` | `NotificationRequestedIntegrationEvent` |

ثبت در Outbox:

```csharp
await moduleDb.AddIntegrationEventAsync(integrationEvent, ct);
await moduleDb.SaveChangesAsync(ct); // همان Transaction
```

مصرف:
- `IntegrationEventHandlerBase<TEvent>`
- مثال: `PaymentSucceededCheckoutHandler` → `CheckoutProcessManager.HandlePaymentSucceededAsync`

```mermaid
sequenceDiagram
  participant Pay as Payment module
  participant OB as OutboxMessages
  participant D as OutboxDispatcher
  participant Ord as Order handler
  Pay->>OB: AddIntegrationEvent(payment.succeeded)
  Pay->>Pay: SaveChanges
  D->>OB: Read pending
  D->>Ord: HandleAsync
  Ord->>Ord: Confirm order + Commit stock
```

## فایل‌های پیاده‌سازی

- `BuildingBlocks.Contracts/IntegrationEvents/*`
- `ModuleDbContextBase.AddIntegrationEventAsync`
- `OutboxMessage.cs`, `OutboxDispatcher.cs`
- `Order.Infrastructure/Checkout/PaymentIntegrationHandlers.cs`

## جایگزین‌ها

- Callback sync از Payment به Order (coupling بیشتر)
- Message Broker خارجی از روز اول
- Shared database trigger

## Trade-offها

Eventual consistency و پیچیدگی Dispatcher در ازای قابلیت اطمینان و جداسازی ماژول‌ها.

## اشتباهات رایج

- تغییر breaking در shape Event بدون Version.
- Publish قبل از Commit.
- Handler غیرidempotent.

## تفاوت با Microservices

همین Recordها می‌توانند روی Kafka/Rabbit بروند. در Monolith، transport = جدول Outbox + Hangfire. قرارداد کسب‌وکار نباید به transport وابسته باشد.
