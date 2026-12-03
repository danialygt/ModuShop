# آزمایش‌های معماری (Architectural Challenges)

این پوشه **فقط آموزشی** است. مثال‌های شکسته را هرگز داخل `src/` کپی نکنید.

هر چالش شامل: صورت‌مسئله، پیاده‌سازی ساده‌لوحانه، چرا بد است، راه درست، ارجاع به تست/کد واقعی.

| # | فایل | موضوع |
| --- | --- | --- |
| 1 | [01-direct-dbcontext-across-modules.fa.md](01-direct-dbcontext-across-modules.fa.md) | دسترسی مستقیم DbContext بین ماژول‌ها |
| 2 | [02-circular-module-dependencies.fa.md](02-circular-module-dependencies.fa.md) | وابستگی دایره‌ای ماژول‌ها |
| 3 | [03-fat-buildingblocks.fa.md](03-fat-buildingblocks.fa.md) | BuildingBlocks چاق |
| 4 | [04-anemic-domain.fa.md](04-anemic-domain.fa.md) | Anemic Domain Model |
| 5 | [05-generic-repository-overuse.fa.md](05-generic-repository-overuse.fa.md) | زیاده‌روی Generic Repository |
| 6 | [06-cqrs-overuse.fa.md](06-cqrs-overuse.fa.md) | زیاده‌روی CQRS |
| 7 | [07-shared-db-vs-ownership.fa.md](07-shared-db-vs-ownership.fa.md) | Shared database در برابر Shared ownership |
| 8 | [08-sync-vs-async.fa.md](08-sync-vs-async.fa.md) | Sync در برابر Async |
| 9 | [09-domain-vs-integration-events.fa.md](09-domain-vs-integration-events.fa.md) | Domain Event در برابر Integration Event |
| 10 | [10-in-memory-event-loss.fa.md](10-in-memory-event-loss.fa.md) | از دست رفتن Event در حافظه |
| 11 | [11-duplicate-event-processing.fa.md](11-duplicate-event-processing.fa.md) | پردازش تکراری Event |
| 12 | [12-transactional-outbox.fa.md](12-transactional-outbox.fa.md) | Transactional Outbox |
| 13 | [13-inbox-deduplication.fa.md](13-inbox-deduplication.fa.md) | Inbox Deduplication |
| 14 | [14-saga-compensation.fa.md](14-saga-compensation.fa.md) | Saga و Compensation |
| 15 | [15-optimistic-concurrency.fa.md](15-optimistic-concurrency.fa.md) | Optimistic Concurrency |
| 16 | [16-distributed-tx-misconceptions.fa.md](16-distributed-tx-misconceptions.fa.md) | باورهای غلط تراکنش توزیع‌شده |
| 17 | [17-idempotent-payment.fa.md](17-idempotent-payment.fa.md) | پرداخت Idempotent |
| 18 | [18-reporting-boundaries.fa.md](18-reporting-boundaries.fa.md) | گزارش‌گیری بدون شکستن مرز |
| 19 | [19-cross-module-validation.fa.md](19-cross-module-validation.fa.md) | Validation بین‌ماژولی |
| 20 | [20-module-extraction.fa.md](20-module-extraction.fa.md) | استخراج ماژول به Microservice |

## ارتباط با کد واقعی

- مرزها: `tests/ArchitectureTests`
- Checkout/Saga: `CheckoutProcessManager`, `CheckoutSaga`
- Outbox: `OutboxMessage`, `OutboxDispatcher`
- Idempotency/Concurrency: `PaymentTransaction`, `StockItem`

برای نظریه به `docs/architecture/` مراجعه کنید.
