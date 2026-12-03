# Workflow: Checkout Sequence

## هدف

مسیر خوش‌حال خرید از Cart تا Order تأییدشده و موجودی Commitشده.

## بازیگرها

Customer UI → `OrderEndpoints` → `StartCheckoutCommand` → `CheckoutProcessManager` → Cart/Inventory/Payment Module APIs → Outbox → Handlers

## مراحل

```mermaid
sequenceDiagram
  actor C as Customer
  participant API as OrderEndpoints
  participant PM as CheckoutProcessManager
  participant Cart as ICartModuleApi
  participant Inv as IInventoryModuleApi
  participant Ord as CustomerOrder
  participant Pay as IPaymentModuleApi
  participant OB as Outbox
  C->>API: POST checkout
  API->>PM: StartAsync
  PM->>Cart: GetCartSnapshotAsync
  loop each item
    PM->>Inv: ReserveAsync
  end
  PM->>Ord: CustomerOrder.Place
  PM->>Pay: InitiateAsync(idempotencyKey)
  PM->>Cart: ClearCartAsync
  Note over C,Pay: Simulated gateway success
  Pay->>OB: payment.succeeded
  OB->>PM: HandlePaymentSucceededAsync
  PM->>Ord: Confirm
  PM->>Inv: CommitAsync
```

## فایل‌های کلیدی

- `CheckoutProcessManager.cs`
- `CheckoutSaga.cs`
- `CustomerOrder.cs`
- `PaymentIntegrationHandlers.cs`
- `OrderEndpoints.cs`
- Frontend مسیر `/payment/:orderId`

## وضعیت‌ها

`CheckoutSaga` + `OrderStatus.PendingPayment` → `Paid`/`Confirmed`؛ Reservationها Active → Committed.
