# ۰۸ — ارتباط بین ماژول‌ها

## مفهوم چیست؟

سه کانال مجاز:
1. **Synchronous Module API** — فراخوانی in-process از طریق Interface قرارداد
2. **Domain Event** — داخل همان ماژول / همان Aggregate boundary
3. **Integration Event** — بین ماژول‌ها، با Outbox/Inbox

## چرا لازم است؟

بدون کانال‌های تعریف‌شده، توسعه‌دهنده به DbContext خارجی یا static service locator پناه می‌برد.

## چه مشکلی را حل می‌کند؟

Coupling پنهان، Dual Write ناامن، و سردرگمی «کی sync و کی async».

## چگونه در ModuShop پیاده شده؟

### ۱) Sync Module API
Contracts:
- `IInventoryModuleApi` — Reserve/Release/Commit/GetStatus
- `ICartModuleApi`, `IPaymentModuleApi`, `IOrderModuleApi`, `ICatalogModuleApi`, `IPricingModuleApi`

مصرف: `CheckoutProcessManager` در شروع Checkout موجودی را Reserve و پرداخت را Initiate می‌کند.

Implementation: `InventoryModuleApi`, `PaymentModuleApi`, … در Infrastructure همان ماژول.

### ۲) Domain Event
داخل Aggregate (`CustomerOrder.Place` → `OrderPlacedDomainEvent`) و انتشار پس از Save در `ModuleDbContextBase`.

### ۳) Integration Event
تعریف در `CommerceIntegrationEvents.cs`:
- `order.placed`, `payment.succeeded`, `payment.failed`, `inventory.reserved`, …
Handler نمونه: `PaymentSucceededCheckoutHandler` / `PaymentFailedCheckoutHandler`

```mermaid
flowchart TB
  subgraph Sync
    CPM[CheckoutProcessManager] -->|IInventoryModuleApi| Inv[Inventory]
    CPM -->|IPaymentModuleApi| Pay[Payment]
  end
  subgraph Async
    Pay -->|Outbox payment.succeeded| Disp[OutboxDispatcher]
    Disp -->|Handler| CPM2[HandlePaymentSucceededAsync]
  end
```

## فایل‌های پیاده‌سازی

- `BuildingBlocks.Contracts/ModuleApis/*`
- `BuildingBlocks.Contracts/IntegrationEvents/*`
- `CheckoutProcessManager.cs`
- `PaymentIntegrationHandlers.cs`
- `OutboxDispatcher.cs`

## جایگزین‌ها

- HTTP داخلی بین ماژول‌ها (رد برای Monolith)
- Bus خارجی Kafka/Rabbit (عمداً نه؛ مگر آزمایش معماری)
- Shared library از Entityها (رد)

## Trade-offها

| کانال | Latency | Coupling | مناسب برای |
| --- | --- | --- | --- |
| Module API | کم | قرارداد sync | Reserve، Initiate Payment |
| Integration Event | بیشتر (Outbox) | زمانی | اطلاع‌رسانی، تکمیل Saga، Accounting |

## اشتباهات رایج

- Domain Event را از ماژول دیگر Subscribe کردن.
- Sync call برای کاری که باید eventual باشد (و برعکس).
- فراموش کردن Inbox هنگام مصرف Integration Event.

## تفاوت با Microservices

Module API به HTTP/gRPC Client تبدیل می‌شود؛ Integration Event به Broker واقعی. قراردادها (`EventType`, version) باید از همین الان پایدار بمانند.
