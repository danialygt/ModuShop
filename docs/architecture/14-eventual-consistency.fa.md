# ۱۴ — Eventual Consistency

## مفهوم چیست؟

سیستم تضمین می‌کند که **اگر به‌روزرسانی‌های جدید متوقف شوند، همهٔ ماژول‌ها در نهایت به حالت سازگار همگرا می‌شوند** — نه اینکه همه خواندن‌ها فوری آخرین حالت جهانی را ببینند.

## چرا لازم است؟

چون Transaction سراسری نداریم و Outbox با تأخیر Dispatch می‌کند.

## چه مشکلی را حل می‌کند؟

انتظار نادرست UI/توسعه‌دهنده که بلافاصله بعد از Initiate Payment، Order حتماً Paid است.

## چگونه در ModuShop پیاده شده؟

حالت‌های میانی واقعی:
- Order: `PendingPayment` تا دریافت `payment.succeeded`
- Inventory: `QuantityReserved` تا Commit یا Release
- Outbox: `ProcessedOnUtc == null` تا Dispatcher موفق شود
- Reservation: `ExpiresAtUtc` به‌عنوان Safety Net

مسیر همگرایی Checkout:
1. Payment Succeeded → Outbox `payment.succeeded`
2. Dispatcher → Order handler
3. `CustomerOrder.Confirm` + `IInventoryModuleApi.CommitAsync`
4. Saga `Completed`

```mermaid
flowchart LR
  A[Payment Succeeded local] -->|eventually| B[Outbox dispatched]
  B -->|eventually| C[Order Confirmed]
  C -->|eventually| D[Stock Committed]
```

## فایل‌های پیاده‌سازی

- `OutboxDispatcher`
- `CheckoutProcessManager.HandlePaymentSucceededAsync`
- `StockItem` reserved/committed quantities
- Hangfire recurring dispatch در `ModuleRegistration`

## جایگزین‌ها

- Strong consistency با 2PC — رد
- Read-your-writes فقط داخل همان ماژول — بله، طبیعی است
- Blocking UI تا تکمیل همه مراحل async — UX بد؛ بهتر است وضعیت Pending نشان داده شود

## Trade-offها

توسعه‌دهنده باید Queryها و UI را برای حالت‌های میانی آماده کند؛ در عوض سیستم در برابر Crash مقاوم‌تر است.

## اشتباهات رایج

- تست flaky که فوری بعد از Command، اثر Integration را assert می‌کند بدون wait/dispatch
- نشان‌دادن «پرداخت موفق» قبل از Confirm سفارش بدون توضیح eventual

## تفاوت با Microservices

تأخیر و احتمال reorder/duplicate بیشتر است؛ Inbox و Idempotency حیاتی‌تر می‌شوند. در Monolith هنوز eventual هستید، فقط transport ساده‌تر است.
