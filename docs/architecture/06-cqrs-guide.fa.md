# ۰۶ — راهنمای CQRS

## مفهوم چیست؟

CQRS یعنی جدا کردن **دستورات تغییر حالت (Command)** از **پرس‌وجوهای خواندن (Query)** با مدل و Handler جدا.

## چرا لازم است؟

Write path نیاز به Invariant و Aggregate دارد؛ Read path اغلب به Projection/DTO سبک نیاز دارد. مخلوط‌کردن آن‌ها Handlerها را چاق و تست را سخت می‌کند.

## چه مشکلی را حل می‌کند؟

یک Service متورم که هم Validate می‌کند، هم Persist، هم DTO پیچیده برای UI می‌سازد.

## چگونه در ModuShop پیاده شده؟

Abstractions در BuildingBlocks:

- `ICommand` / `ICommandHandler` — `BuildingBlocks.Application/Abstractions/Messaging/`
- `IQuery` / `IQueryHandler`
- Pipeline: `ValidationBehavior`, `LoggingBehavior` + MediatR در `ModuleRegistration`

### نمونه‌های واقعی
| نوع | مثال | مسیر |
| --- | --- | --- |
| Command | `StartCheckoutCommand` | `Order.Application/Commands/StartCheckout/` |
| Command | `PlaceOrderCommand`, `ConfirmOrderCommand`, `CancelOrderCommand` | همان ماژول |
| Command | `InitiatePaymentCommand`, `HandlePaymentCallbackCommand` | `Payment.Application/Commands/` |
| Command | `CreateStockItemCommand` | `Inventory.Application/Commands/` |
| Query | `GetOrderQuery` | `Order.Application/Queries/GetOrder/` |
| Query | `GetPaymentQuery`, `GetStockQuery`, `GetProductPriceQuery` | ماژول‌های مربوط |

```mermaid
sequenceDiagram
  participant EP as OrderEndpoints
  participant M as MediatR
  participant H as StartCheckoutHandler
  participant PM as CheckoutProcessManager
  EP->>M: StartCheckoutCommand
  M->>H: Handle
  H->>PM: StartAsync
  PM-->>H: CheckoutStartResult
  H-->>EP: Result
```

**نکته:** در ModuShop، CQRS به معنی Database جدا برای Read نیست؛ معمولاً همان Schema ماژول خوانده می‌شود. جداسازی در سطح Application است.

## فایل‌های پیاده‌سازی

- Messaging abstractions و Behaviors
- Command/Query پوشه‌ها در هر `*.Application`
- Endpointها که Command/Query را send می‌کنند: `OrderEndpoints.cs`, `PaymentEndpoints.cs`

## جایگزین‌ها

- CRUD Service یکپارچه
- CQRS کامل با Read DB / Event-sourced projections (سنگین برای این پروژه)
- Minimal API بدون MediatR (ممکن؛ ولی pipeline validation/logging از دست می‌رود)

## Trade-offها

تعداد فایل بیشتر در ازای Handlerهای تست‌پذیر و مسئولیت واحد. Overuse CQRS برای CRUD بی‌قانون هزینه بی‌فایده است (چالش #6).

## اشتباهات رایج

- Command که دادهٔ زیاد UI برمی‌گرداند به‌جای Query جدا.
- Query که State را تغییر می‌دهد.
- یک Handler برای چند use-case نامرتبط.

## تفاوت با Microservices

در سیستم توزیع‌شده، Read model اغلب از Integration Event ساخته می‌شود. اینجا همان ایده برای Reporting/Notification آماده است، اما هستهٔ Query هنوز داخل ماژول مالک داده است.
