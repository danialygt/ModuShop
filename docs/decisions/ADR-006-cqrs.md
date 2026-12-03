# ADR-006: CQRS

- Status: Accepted
- Date: 2026-03-12

## Context

Write path نیاز به Aggregate و Invariant دارد؛ Read path به Query/DTO سبک.

## Decision

CQRS در سطح Application با MediatR:
- `ICommand` / `IQuery` در BuildingBlocks.Application
- Behaviors: Validation + Logging
- نمونه‌ها: `StartCheckoutCommand`, `GetOrderQuery`, `InitiatePaymentCommand`

جداسازی فیزیکی Read Database هدف فاز فعلی نیست.

## Consequences

تعداد فایل بیشتر؛ Handlerهای واضح‌تر؛ خطر Overuse برای CRUD بی‌قانون (مستند در challenges).

## Alternatives

Service لایه‌ای یکپارچه؛ CQRS کامل با Event-sourced read models.
