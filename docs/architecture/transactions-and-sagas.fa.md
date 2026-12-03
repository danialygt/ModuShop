# تراکنش‌ها و Saga

## اصل

هر ماژول Transaction خودش را دارد. **Distributed Transaction / 2PC بین ماژول‌ها نداریم.**  
فرآیند چندمرحله‌ای مثل Checkout با **Saga (orchestration یا choreography)** و Compensation مدیریت می‌شود.

## Checkout Saga (خلاصه)

1. Order ایجاد می‌شود (`Placed` → `AwaitingPayment`)
2. Inventory reserve می‌شود
3. Payment initiate می‌شود
4. در موفقیت: Payment confirm → Inventory commit → Order `Paid`
5. در شکست: Inventory release → Order `PaymentFailed` / `Cancelled`

## شش سناریوی شکست آموزشی

### ۱) Insufficient stock هنگام Reserve
- علامت: `inventory.insufficient_stock`
- واکنش: Checkout fail می‌شود؛ Order ایجادنشده یا Cancelled؛ هیچ Payment شروع نمی‌شود.

### ۲) Timeout در Payment Gateway بعد از Reserve
- موجودی رزرو شده مانده است.
- واکنش: Timeout handler / Expiration job رزرو را `Release` می‌کند؛ Order به `PaymentFailed` می‌رود.

### ۳) Payment declined (رد پرداخت)
- Callback با `success=false`.
- واکنش: Release Inventory + Cancel/PaymentFailed Order؛ Integration Event `payment.failed`.

### ۴) Crash بعد از Commit محلی ولی قبل از Dispatch Outbox
- داده و Outbox row داخل DB هستند، اما Event هنوز publish نشده.
- واکنش: Outbox Dispatcher بعد از Restart پیام را می‌فرستد (eventually consistent).

### ۵) شکست Handler پایین‌دستی (مثلاً Shipping/Accounting)
- Inbox پیام را گرفته ولی پردازش fail شده.
- واکنش: Retry با backoff؛ تا وقتی Inbox processed نشود دوباره تلاش می‌شود؛ نباید side-effect تکراری بدون idempotency key انجام شود.

### ۶) شکست Compensation (Release Inventory بعد از Cancel پرداخت)
- Payment fail شده ولی Release خطا می‌دهد یا Concurrent update رخ می‌دهد.
- واکنش: Retry compensation؛ Alert/Audit؛ Reservation Expiration به‌عنوان Safety Net رزروهای منقضی را آزاد می‌کند.

## نکات پیاده‌سازی

- Idempotency Key برای Payment callback اجباری است.
- Reservation باید TTL داشته باشد.
- RowVersion روی Stock برای جلوگیری از Oversell در Concurrent checkout.
