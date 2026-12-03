# ۱۵ — Idempotency

## مفهوم چیست؟

عملیات idempotent با تکرار همان درخواست، **اثر کسب‌وکار یکسانی** می‌گذارد (نه اینکه لزوماً HTTP 200 یکسان برگرداند، بلکه state نهایی تکراری نشود).

## چرا لازم است؟

Gateway ممکن است callback را دوبار بفرستد؛ Outbox at-least-once است؛ کاربر دکمه را دوبار می‌زند.

## چه مشکلی را حل می‌کند؟

پرداخت دوبار موفق، Commit دوبار موجودی، Confirm تکراری که exception می‌دهد یا حسابداری را خراب می‌کند.

## چگونه در ModuShop پیاده شده؟

### Payment
- `PaymentTransaction.IdempotencyKey` اجباری در `Initiate`
- `CheckoutProcessManager` کلید `checkout:{sagaId}` می‌سازد
- `ApplyCallback`: اگر وضعیت terminal باشد (`Succeeded/Failed/Refunded`) → `false` و ignore

### Inventory
- `StockItem.Reserve` با همان `reservationId`: اگر Active باشد همان را برمی‌گرداند
- `Release`/`Commit` روی وضعیت غیرActive عمدتاً no-op یا guard دارند

### Saga
- `HandlePaymentSucceededAsync` اگر `Completed` → Success
- `HandlePaymentFailedAsync` اگر `Compensated/Failed` → Success

### Inbox
- ایندکس یکتا `(Id, Consumer)` برای جلوگیری از پردازش مؤثر تکراری Integration Event

```mermaid
flowchart TB
  CB[Payment callback #1] --> Apply[ApplyCallback]
  Apply -->|first| Succ[Status=Succeeded + DomainEvent]
  CB2[Payment callback #2] --> Apply2[ApplyCallback]
  Apply2 -->|terminal| Ignore[return false]
```

## فایل‌های پیاده‌سازی

- `PaymentTransaction.cs`
- `HandlePaymentCallbackCommand`
- `StockItem.cs`
- `CheckoutProcessManager.cs`
- `InboxMessage` configuration
- Unit: `PaymentTests`, concurrency/inventory tests

## جایگزین‌ها

- Idempotency store جدا (Redis) برای APIهای عمومی
- Exactly-once broker myth بدون Handler idempotent — کافی نیست

## Trade-offها

کلید idempotency باید با دقت انتخاب شود (خیلی درشت = قفل اشتباه؛ خیلی ریز = تکرار اثر).

## اشتباهات رایج

- فقط «چک کردن» بدون unique constraint
- Idempotency فقط در UI
- تولید Guid جدید برای هر retry به‌جای همان کلید

## تفاوت با Microservices

همان الگو + معمولاً Idempotency-Key در HTTP و ذخیرهٔ توزیع‌شده. Domain guards اینجا همچنان ضروری‌اند.
