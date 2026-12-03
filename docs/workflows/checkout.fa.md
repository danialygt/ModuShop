# Workflow: Checkout

## بازیگرها

Customer UI → API Host → Order → Inventory → Payment → (Shipping/Accounting/Notification)

## مراحل Happy Path

1. Customer آیتم‌ها را به Cart اضافه می‌کند.
2. `POST /checkout` سفارش می‌سازد و موجودی را Reserve می‌کند.
3. Order به `AwaitingPayment` می‌رود.
4. Frontend به `/payment/:orderId` می‌رود و Initiate را صدا می‌زند.
5. Simulate success → Payment confirm.
6. Inventory Commit + Order `Paid`.
7. Orders list سفارش را نشان می‌دهد.

## Compensation Path

اگر پرداخت fail/timeout شود:

1. Payment failed event
2. Inventory Release
3. Order `PaymentFailed` یا `Cancelled`
4. Cart می‌تواند برای تلاش مجدد باقی بماند (سیاست محصول)

## Observability آموزشی

- Outbox lag
- Reservation expiration count
- Concurrent reservation conflicts (`DbUpdateConcurrencyException`)
