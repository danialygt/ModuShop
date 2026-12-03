# ADR-005: Saga Pattern

- Status: Accepted
- Date: 2026-03-12

## Context

Checkout و Return چند ماژول را درگیر می‌کنند و ACID سراسری نداریم.

## Decision

- Orchestration برای Checkout: `CheckoutProcessManager` + state `CheckoutSaga`
- Return: `ReturnSaga`
- Compensation: `IInventoryModuleApi.ReleaseAsync` در شکست پرداخت
- سیگنال تکمیل از Integration Event (`payment.succeeded` / `payment.failed`)

## Consequences

وضعیت میانی صریح (`PendingPayment`, Active reservation)؛ پیچیدگی Process Manager؛ Idempotent handlers الزامی.

## Alternatives

Choreography خالص، Workflow engine خارجی، 2PC — رد برای پیش‌فرض پروژه.
