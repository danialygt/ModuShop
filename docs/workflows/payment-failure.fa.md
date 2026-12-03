# Workflow: Payment Failure

## هدف

وقتی پرداخت fail/timeout/decline می‌شود، موجودی آزاد و سفارش لغو شود بدون موجودی قفل‌مانده.

## مسیر

```mermaid
sequenceDiagram
  participant Pay as PaymentTransaction
  participant OB as Outbox
  participant H as PaymentFailedCheckoutHandler
  participant PM as CheckoutProcessManager
  participant Ord as CustomerOrder
  participant Inv as IInventoryModuleApi
  Pay->>Pay: ApplyCallback(success=false)
  Pay->>OB: payment.failed
  OB->>H: Handle
  H->>PM: HandlePaymentFailedAsync
  PM->>Ord: Cancel(reason)
  PM->>Inv: ReleaseAsync (each reservation)
  PM->>PM: saga Compensated
```

## نکات

- `ApplyCallback` روی وضعیت terminal تکراری را نادیده می‌گیرد.
- اگر Release شکست بخورد: Retry + Safety Net `StockReservation.ExpiresAtUtc`.
- Idempotency: اگر Saga از قبل Compensated باشد، Success خالی.

## فایل‌ها

- `PaymentTransaction.ApplyCallback`
- `PaymentFailedCheckoutHandler`
- `CheckoutProcessManager.HandlePaymentFailedAsync`
- `StockItem.Release`
