# مستندات ModuShop

ModuShop یک پروژهٔ آموزشی برای پیاده‌سازی **Modular Monolith** روی .NET است: یک Deployable واحد با مرزهای ماژول واضح، Schemaهای جدا، و ارتباط کنترل‌شده بین ماژول‌ها.

## ساختار مستندات

| مسیر | موضوع |
| --- | --- |
| [architecture/overview.fa.md](architecture/overview.fa.md) | قوانین Modular Monolith |
| [architecture/module-communication.fa.md](architecture/module-communication.fa.md) | Sync API، Domain Event، Integration Event، Outbox/Inbox |
| [architecture/transactions-and-sagas.fa.md](architecture/transactions-and-sagas.fa.md) | تراکنش‌ها، Saga و سناریوهای شکست |
| [decisions/001-modular-monolith.fa.md](decisions/001-modular-monolith.fa.md) | ADR انتخاب Modular Monolith |
| [decisions/002-outbox-inbox.fa.md](decisions/002-outbox-inbox.fa.md) | ADR الگوی Outbox/Inbox |
| [modules/inventory.fa.md](modules/inventory.fa.md) | ماژول Inventory |
| [modules/order-payment.fa.md](modules/order-payment.fa.md) | ماژول‌های Order و Payment |
| [workflows/checkout.fa.md](workflows/checkout.fa.md) | جریان Checkout |
| [tutorials/getting-started.fa.md](tutorials/getting-started.fa.md) | شروع کار |

## اجزای اصلی Repository

- `src/BuildingBlocks` — Domain/Application/Infrastructure مشترک + Contracts
- `src/Modules/*` — ماژول‌های کسب‌وکار (هر کدام Domain / Application / Infrastructure / Presentation)
- `src/Host` — API Host و Bootstrapper
- `frontend/modushop-web` — UI با Vite + React
- `tests` — Unit / Architecture / Integration / EndToEnd

اصطلاحات فنی انگلیسی (مانند Aggregate، Outbox، Saga) عمداً حفظ شده‌اند.
