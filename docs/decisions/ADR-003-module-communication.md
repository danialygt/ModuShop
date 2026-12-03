# ADR-003: Module Communication

- Status: Accepted
- Date: 2026-03-12

## Context

Checkout نیاز به Reserve موجودی و Initiate پرداخت دارد؛ تکمیل پرداخت باید Order و Inventory را به‌روز کند بدون coupling ساختاری.

## Decision

سه کانال:
1. **Sync Module API** در `BuildingBlocks.Contracts.ModuleApis` (مثلاً `IInventoryModuleApi`)
2. **Domain Event** داخل ماژول (MediatR پس از Save در `ModuleDbContextBase`)
3. **Integration Event** بین‌ماژولی با Outbox (`CommerceIntegrationEvents`)

ممنوع: ارجاع به Infrastructure/Domain ماژول دیگر، HTTP داخلی بین ماژول‌ها، Broker خارجی به‌عنوان پیش‌فرض.

## Consequences

`CheckoutProcessManager` فقط به Contracts وابسته است؛ Handlerهایی مثل `PaymentSucceededCheckoutHandler` Saga را جلو می‌برند.

## Alternatives

Shared Entity libraries، TransactionScope مشترک، Kafka از روز اول — رد یا به تعویق.
