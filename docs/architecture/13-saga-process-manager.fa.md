# ۱۳ — Saga / Process Manager

## مفهوم چیست؟

Saga یک Workflow چندمرحله‌ای است که هر مرحله Transaction محلی دارد و در شکست، **Compensation** اجرا می‌کند. Process Manager وضعیت Workflow را نگه می‌دارد و تصمیم می‌گیرد مرحلهٔ بعد چیست.

## چرا لازم است؟

Checkout و Return چند ماژول را درگیر می‌کنند و نمی‌توانند یک ACID سراسری داشته باشند.

## چه مشکلی را حل می‌کند؟

سفارش پرداخت‌شده بدون Commit موجودی، یا موجودی قفل‌مانده بعد از شکست پرداخت.

## چگونه در ModuShop پیاده شده؟

### Checkout (Orchestration)
- State: `CheckoutSaga` در `Order.Domain/Sagas/CheckoutSaga.cs`
- Orchestrator: `CheckoutProcessManager` در Application
- مراحل: Validate cart → Reserve inventory → Create `CustomerOrder` → Initiate payment → (async) Confirm/Compensate
- رویداد ورودی تکمیل: `PaymentSucceededCheckoutHandler` / `PaymentFailedCheckoutHandler`

### Return/Refund
- `ReturnSaga` در `Return.Domain/Sagas/ReturnSaga.cs`
- حالت‌ها: Started → Approved → Inspected → RefundInitiated → Completed (+ Compensating/Failed)

```mermaid
stateDiagram-v2
  [*] --> Started
  Started --> CartValidated
  CartValidated --> Reserved
  Reserved --> OrderCreated
  OrderCreated --> PaymentInitiated
  PaymentInitiated --> Completed: payment.succeeded
  PaymentInitiated --> Compensating: payment.failed
  Compensating --> Compensated
```

Idempotency در Process Manager:
- اگر Saga از قبل `Completed` باشد، `HandlePaymentSucceededAsync` Succes خالی برمی‌گرداند.
- اگر `Compensated`/`Failed` باشد، failure handler no-op است.

## فایل‌های پیاده‌سازی

- `CheckoutProcessManager.cs`
- `CheckoutSaga.cs` + `CheckoutSagaConfiguration`
- `PaymentIntegrationHandlers.cs`
- `ReturnSaga.cs` + Return configurations
- Unit/E2E stubs مرتبط با checkout

## جایگزین‌ها

| سبک | توضیح |
| --- | --- |
| Orchestration (انتخاب Checkout) | یک مدیر مرکزی وضعیت را می‌داند |
| Choreography | هر Event مرحله بعد را trigger می‌کند؛ دیباگ سخت‌تر |
| Workflow engine خارجی | برای این مرجع آموزشی بیش از نیاز |

## Trade-offها

Orchestration خوانایی Workflow را بالا می‌برد ولی Order module به Contracts چند ماژول وابسته می‌شود (عمدی و کنترل‌شده).

## اشتباهات رایج

- Saga بدون persist state (فقط متغیر حافظه)
- Compensation غیرidempotent
- قاطی‌کردن Domain Event داخلی با سیگنال تکمیل Saga

## تفاوت با Microservices

Process Manager ممکن است سرویس جدا شود یا با Temporal/Cadence پیاده شود؛ مدل حالت و Compensation یکسان می‌ماند.
