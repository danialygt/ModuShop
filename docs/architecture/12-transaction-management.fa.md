# ۱۲ — مدیریت تراکنش

## مفهوم چیست؟

هر ماژول Unit of Work / DbContext خودش را دارد. **Distributed Transaction بین ماژول‌ها نداریم.** هماهنگی چندمرحله‌ای با Saga و Compensation است.

## چرا لازم است؟

تراکنش مشترک بین‌ماژولی مرز Ownership را می‌شکند و استخراج را غیرممکن می‌کند.

## چه مشکلی را حل می‌کند؟

توهم Consistency فوری بین Order و Inventory و Payment در یک `BEGIN TRAN` سراسری.

## چگونه در ModuShop پیاده شده؟

- `IOrderUnitOfWork` + `OrderDbContext` برای Persist سفارش و `CheckoutSaga`
- Inventory و Payment هر کدام SaveChanges خود را internally در Module API انجام می‌دهند
- `CheckoutProcessManager` مراحل را پشت سر هم هماهنگ می‌کند؛ در شکست، `ReleaseAsync` جبرانی صدا زده می‌شود

سناریوهای شکست آموزشی (مهاجرت از `transactions-and-sagas.fa.md`):

1. Insufficient stock هنگام Reserve → Checkout fail؛ Payment شروع نمی‌شود.
2. Timeout درگاه پس از Reserve → Release / Expiration؛ Order Cancel/PaymentFailed.
3. Payment declined → `payment.failed` → Release + Cancel.
4. Crash بعد از Commit محلی قبل از Dispatch Outbox → Dispatcher بعد از Restart می‌فرستد.
5. شکست Handler پایین‌دستی → Retry + Inbox idempotency.
6. شکست Compensation → Retry + Safety Net انقضای Reservation (`ExpiresAtUtc` حدود ۱۵ دقیقه در `StockReservation`).

```mermaid
sequenceDiagram
  participant CPM as CheckoutProcessManager
  participant Inv as Inventory UoW
  participant Ord as Order UoW
  participant Pay as Payment UoW
  CPM->>Inv: Reserve (local TX)
  CPM->>Ord: Place order + saga (local TX)
  CPM->>Pay: Initiate (local TX)
  Note over CPM,Pay: No shared ambient transaction
```

## فایل‌های پیاده‌سازی

- `CheckoutProcessManager.cs`
- `CheckoutSaga.cs`
- `OrderPersistence.cs` / `IOrderUnitOfWork`
- `StockItem.Reserve/Release/Commit`
- `PaymentTransaction.ApplyCallback`

## جایگزین‌ها

- 2PC / TransactionScope across contexts — رد شده
- Orchestrator خارجی — بیش از نیاز فعلی
- Single DbContext — نقض isolation

## Trade-offها

Consistency بین‌ماژولی eventual است؛ باید UX و Monitoring برای حالت‌های میانی (PendingPayment، Active reservation) طراحی شود.

## اشتباهات رایج

- باز کردن TransactionScope دور چند Module API
- فرض اینکه Reserve و PlaceOrder اتمیک‌اند بدون Compensation
- نادیده گرفتن TTL رزرو

## تفاوت با Microservices

همان محدودیت، فقط با latency و failure mode شبکه بیشتر. Saga اینجا تمرین همان مدل است.
