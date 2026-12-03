# ماژول‌های Order و Payment

## Order

مسئول چرخهٔ عمر سفارش و هماهنگی Checkout.

### وضعیت‌ها (`OrderStatus`)

`Draft → Placed → AwaitingPayment → Paid → Fulfilled → Completed`  
انشعاب‌ها: `PaymentFailed`, `Cancelled`

انتقال نامعتبر `order.invalid_transition` پرتاب می‌کند.

### نکات

- خطوط سفارش (`OrderLine`) فقط در Draft قابل افزودن‌اند.
- Total با Value Object `Money` محاسبه می‌شود.
- بعد از Place، Integration Eventهایی مثل `order.placed` از طریق Outbox منتشر می‌شوند.

## Payment

مسئول شروع پرداخت، Callback شبیه‌سازی‌شده، و Idempotency.

### جریان

1. `InitiateAsync(orderId, amount, currency, idempotencyKey)`
2. UI صفحهٔ Payment Simulation را نشان می‌دهد
3. `ConfirmCallbackAsync(..., success)` نتیجه را ثبت می‌کند
4. در موفقیت: `payment.succeeded` → Order MarkPaid + Inventory Commit
5. در شکست: `payment.failed` → Inventory Release + Order Cancel/PaymentFailed

### قواعد آموزشی

- Callback تکراری با همان idempotency key نباید Payment را دوبار موفق کند.
- Payment هرگز مستقیماً به DbContext مربوط به Order/Inventory دسترسی ندارد؛ فقط Module API / Events.
