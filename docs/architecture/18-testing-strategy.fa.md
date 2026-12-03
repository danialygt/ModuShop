# ۱۸ — استراتژی تست

## مفهوم چیست؟

هرم تست متناسب با Modular Monolith: Unit برای Domain، Architecture برای مرزها، Integration برای Persistence/Outbox/Concurrency، E2E برای Workflowهای کلیدی.

## چرا لازم است؟

بدون تست معماری، مرز ماژول در Code Review به‌مرور می‌شکند. بدون Integration، Optimistic concurrency و Inbox فقط روی کاغذ درست‌اند.

## چه مشکلی را حل می‌کند؟

اطمینان کاذب از Unit Testهایی که DbContext خارجی را mock کرده‌اند ولی FK/RowVersion واقعی را نمی‌سنجند.

## چگونه در ModuShop پیاده شده؟

| لایه | پروژه | نمونه |
| --- | --- | --- |
| Unit | `tests/UnitTests/ModuShop.UnitTests` | `OrderTests`, `StockItemTests`, `PaymentTests`, `MoneyTests` |
| Architecture | `tests/ArchitectureTests` | `ModuleBoundaryTests`, `ArchUnitLayerTests` |
| Integration | `tests/IntegrationTests` | `InventoryConcurrencyTests` + `DockerFactAttribute` |
| End-to-End | `tests/EndToEndTests` | `CheckoutWorkflowStubTests` |

قواعد:
- Domain invariants بدون Database
- Integration با SQL واقعی (Testcontainers)؛ نه EF InMemory
- Architecture با بررسی Referenceهای Assembly

```mermaid
flowchart TB
  U[Unit Domain] --> A[Architecture boundaries]
  A --> I[Integration SQL]
  I --> E[E2E workflows]
```

## فایل‌های پیاده‌سازی

- کل پوشه `tests/`
- `DockerFactAttribute.cs` برای skip بدون Docker

## جایگزین‌ها

- فقط E2E — کند و شکننده
- فقط Unit — کور نسبت به مرز و SQL
- Snapshot تست معماری دستی — فراموش می‌شود

## Trade-offها

Integration وابسته به Docker است؛ در CI باید سرویس Docker در دسترس باشد یا تست‌ها صریحاً skip شوند (وضعیت فعلی documented).

## اشتباهات رایج

- تست کردن Implementation detail خصوصی به‌جای رفتار
- Disable کردن Architecture tests وقتی fail می‌شوند
- Assert نکردن Idempotency در callback تکراری

## تفاوت با Microservices

Contract tests بین سرویس‌ها و تست‌های شبکه اضافه می‌شوند. Architecture tests اینجا جایگزین بخشی از آن انضباط است.
