# مستندات ModuShop

ModuShop یک پروژهٔ آموزشی برای پیاده‌سازی **Modular Monolith** روی .NET است: یک Deployable واحد با مرزهای ماژول واضح، Schemaهای جدا، و ارتباط کنترل‌شده بین ماژول‌ها.

اصطلاحات فنی انگلیسی (Aggregate، Outbox، Saga، DbContext، …) عمداً حفظ شده‌اند.

## معماری

| سند | موضوع |
| --- | --- |
| [01-overview.fa.md](architecture/01-overview.fa.md) | نمای کلی |
| [02-modular-monolith-explained.fa.md](architecture/02-modular-monolith-explained.fa.md) | توضیح Modular Monolith |
| [03-module-boundaries.fa.md](architecture/03-module-boundaries.fa.md) | مرز ماژول |
| [04-dependency-rules.fa.md](architecture/04-dependency-rules.fa.md) | قوانین وابستگی |
| [05-ddd-guide.fa.md](architecture/05-ddd-guide.fa.md) | DDD |
| [06-cqrs-guide.fa.md](architecture/06-cqrs-guide.fa.md) | CQRS |
| [07-database-isolation.fa.md](architecture/07-database-isolation.fa.md) | ایزوله DB |
| [08-module-communication.fa.md](architecture/08-module-communication.fa.md) | ارتباط ماژول‌ها |
| [09-domain-events.fa.md](architecture/09-domain-events.fa.md) | Domain Events |
| [10-integration-events.fa.md](architecture/10-integration-events.fa.md) | Integration Events |
| [11-outbox-inbox.fa.md](architecture/11-outbox-inbox.fa.md) | Outbox/Inbox |
| [12-transaction-management.fa.md](architecture/12-transaction-management.fa.md) | تراکنش‌ها |
| [13-saga-process-manager.fa.md](architecture/13-saga-process-manager.fa.md) | Saga |
| [14-eventual-consistency.fa.md](architecture/14-eventual-consistency.fa.md) | Eventual Consistency |
| [15-idempotency.fa.md](architecture/15-idempotency.fa.md) | Idempotency |
| [16-concurrency.fa.md](architecture/16-concurrency.fa.md) | Concurrency |
| [17-security.fa.md](architecture/17-security.fa.md) | امنیت |
| [18-testing-strategy.fa.md](architecture/18-testing-strategy.fa.md) | تست |
| [19-deployment.fa.md](architecture/19-deployment.fa.md) | استقرار |
| [20-modular-monolith-vs-microservices.fa.md](architecture/20-modular-monolith-vs-microservices.fa.md) | مقایسه با Microservices |

> اسناد قدیمی `architecture/overview.fa.md`، `module-communication.fa.md`، `transactions-and-sagas.fa.md` به فایل‌های شماره‌دار مهاجرت/ادغام شده‌اند؛ برای مطالعه از جدول بالا استفاده کنید.

## تصمیم‌ها (ADR)

| ADR | موضوع |
| --- | --- |
| [ADR-001-modular-monolith.md](decisions/ADR-001-modular-monolith.md) | انتخاب Modular Monolith |
| [ADR-002-module-database-ownership.md](decisions/ADR-002-module-database-ownership.md) | مالکیت داده |
| [ADR-003-module-communication.md](decisions/ADR-003-module-communication.md) | ارتباط ماژول‌ها |
| [ADR-004-outbox-pattern.md](decisions/ADR-004-outbox-pattern.md) | Outbox |
| [ADR-005-saga-pattern.md](decisions/ADR-005-saga-pattern.md) | Saga |
| [ADR-006-cqrs.md](decisions/ADR-006-cqrs.md) | CQRS |
| [ADR-007-host-composition.md](decisions/ADR-007-host-composition.md) | ترکیب Host |
| [ADR-008-file-storage.md](decisions/ADR-008-file-storage.md) | ذخیره فایل / MinIO |

## Workflowها

| سند | موضوع |
| --- | --- |
| [checkout-sequence.fa.md](workflows/checkout-sequence.fa.md) | توالی Checkout |
| [payment-failure.fa.md](workflows/payment-failure.fa.md) | شکست پرداخت |
| [inventory-concurrency.fa.md](workflows/inventory-concurrency.fa.md) | رقابت موجودی |
| [return-refund.fa.md](workflows/return-refund.fa.md) | مرجوعی و Refund |
| [multi-vendor-order.fa.md](workflows/multi-vendor-order.fa.md) | سفارش چندفروشنده |

## آموزش‌ها (Tutorials)

| سند | موضوع |
| --- | --- |
| [getting-started.fa.md](tutorials/getting-started.fa.md) | شروع کار |
| [add-a-new-module.fa.md](tutorials/add-a-new-module.fa.md) | ماژول جدید |
| [add-a-new-command.fa.md](tutorials/add-a-new-command.fa.md) | Command |
| [add-a-new-query.fa.md](tutorials/add-a-new-query.fa.md) | Query |
| [add-a-new-domain-event.fa.md](tutorials/add-a-new-domain-event.fa.md) | Domain Event |
| [add-a-new-integration-event.fa.md](tutorials/add-a-new-integration-event.fa.md) | Integration Event |
| [add-a-new-background-job.fa.md](tutorials/add-a-new-background-job.fa.md) | Background Job |
| [add-a-new-api-endpoint.fa.md](tutorials/add-a-new-api-endpoint.fa.md) | API Endpoint |

## چالش‌های معماری

مجموعهٔ ۲۰ آزمایش آموزشی: [challenges/README.fa.md](challenges/README.fa.md)

## ماژول‌ها و وضعیت

- [modules/inventory.fa.md](modules/inventory.fa.md)
- [modules/order-payment.fa.md](modules/order-payment.fa.md)
- [PROJECT-STATUS.fa.md](PROJECT-STATUS.fa.md)
- [IMPLEMENTATION-PLAN.fa.md](IMPLEMENTATION-PLAN.fa.md)

## اجزای اصلی Repository

- `src/BuildingBlocks` — Domain/Application/Infrastructure مشترک + Contracts
- `src/Modules/*` — ۱۸ ماژول کسب‌وکار
- `src/Host` — API Host و Bootstrapper
- `frontend/modushop-web` — UI با Vite + React
- `tests` — Unit / Architecture / Integration / EndToEnd
- `infra/docker` — Compose و Dockerfile

## کلاس‌های مرجع برای مطالعه

| کلاس | مسیر تقریبی |
| --- | --- |
| `CustomerOrder` | `Order.Domain/Entities` |
| `StockItem` | `Inventory.Domain/Entities` |
| `PaymentTransaction` | `Payment.Domain/Entities` |
| `CheckoutProcessManager` | `Order.Application/Checkout` |
| `CheckoutSaga` / `ReturnSaga` | Domain/Sagas |
| `ModuleDbContextBase` | BuildingBlocks.Infrastructure |
| `OutboxMessage` / `OutboxDispatcher` | BuildingBlocks.Infrastructure |
| `IdentitySeeder` | Identity.Infrastructure/Auth |
